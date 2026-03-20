using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Generic_Crud.BusinessLogic.Mapping;
using Generic_Crud.DataAccess.Repositories;
using Generic_Crud.Entities.Common;
using Generic_Crud.Entities.Models;
using Microsoft.Extensions.DependencyInjection;

namespace Generic_Crud.BusinessLogic.Services;

public class GenericService : IGenericService
{
    private readonly IServiceProvider _serviceProvider;

    public GenericService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<OperationResult<IEnumerable<object>>> GetAllAsync(Type readDtoType, Type entityType)
    {
        var (repo, method) = GetRepositoryAndMethod(entityType, nameof(IGenericRepository<BaseEntity>.GetAllAsync));

        var task = (Task)method.Invoke(repo, null)!;
        await task.ConfigureAwait(false);

        var resultProperty = task.GetType().GetProperty("Result")!;
        var entities = (IEnumerable<object>)resultProperty.GetValue(task)!;

        var dtos = entities.Select(e => MappingHelper.MapTo(e, readDtoType)).ToList();

        return OperationResult<IEnumerable<object>>.Success(dtos);
    }

    public async Task<OperationResult<object>> GetByIdAsync(Type readDtoType, Type entityType, Guid id)
    {
        var entity = await FindEntityByIdAsync(entityType, id);

        if (entity is null)
            return OperationResult<object>.NotFound($"No se encontró {entityType.Name} con Id '{id}'.");

        var dto = MappingHelper.MapTo(entity, readDtoType);
        return OperationResult<object>.Success(dto);
    }

    public async Task<OperationResult<object>> AddAsync(Type createDtoType, Type readDtoType, Type entityType, object dto)
    {
        // Validar DataAnnotations del DTO
        var annotationErrors = ValidateDataAnnotations(dto);
        if (annotationErrors.Count > 0)
            return OperationResult<object>.ValidationFailure(annotationErrors);

        // Validar strings vacíos o solo espacios en propiedades [Required]
        var emptyStringErrors = ValidateEmptyStrings(dto);
        if (emptyStringErrors.Count > 0)
            return OperationResult<object>.ValidationFailure(emptyStringErrors);

        // Validar FKs (propiedades que terminan en "Id" y son Guid)
        var fkErrors = await ValidateForeignKeysAsync(dto, entityType);
        if (fkErrors.Count > 0)
            return OperationResult<object>.ValidationFailure(fkErrors);

        var entity = Activator.CreateInstance(entityType)!;
        MappingHelper.ApplyPartialUpdate(dto, entity);

        var (repo, method) = GetRepositoryAndMethod(entityType, nameof(IGenericRepository<BaseEntity>.AddAsync));

        var task = (Task)method.Invoke(repo, new[] { entity })!;
        await task.ConfigureAwait(false);

        var resultProperty = task.GetType().GetProperty("Result")!;
        var savedEntity = resultProperty.GetValue(task)!;

        var readDto = MappingHelper.MapTo(savedEntity, readDtoType);
        return OperationResult<object>.Created(readDto);
    }

    public async Task<OperationResult> UpdateAsync(Type updateDtoType, Type entityType, Guid id, object dto)
    {
        // Validar que al menos un campo venga con valor
        var hasAnyValue = HasAnyNonNullProperty(dto);
        if (!hasAnyValue)
            return OperationResult.Failure("Debe enviar al menos un campo para actualizar.");

        // Validar DataAnnotations (ej: MaxLength, Range, etc.)
        var annotationErrors = ValidateDataAnnotations(dto);
        if (annotationErrors.Count > 0)
            return OperationResult.ValidationFailure(annotationErrors);

        // Validar strings vacíos en propiedades que vinieron con valor
        var emptyStringErrors = ValidateEmptyStringsForUpdate(dto);
        if (emptyStringErrors.Count > 0)
            return OperationResult.ValidationFailure(emptyStringErrors);

        // Validar FKs que vengan con valor
        var fkErrors = await ValidateForeignKeysAsync(dto, entityType);
        if (fkErrors.Count > 0)
            return OperationResult.ValidationFailure(fkErrors);

        var entity = await FindEntityByIdAsync(entityType, id);

        if (entity is null)
            return OperationResult.NotFound($"No se encontró {entityType.Name} con Id '{id}'.");

        // Aplicar solo las propiedades que vienen con valor (update parcial)
        MappingHelper.ApplyPartialUpdate(dto, entity);

        var (repo, method) = GetRepositoryAndMethod(entityType, nameof(IGenericRepository<BaseEntity>.UpdateAsync));

        var task = (Task)method.Invoke(repo, new[] { entity })!;
        await task.ConfigureAwait(false);

        return OperationResult.NoContent();
    }

    public async Task<OperationResult> DeleteAsync(Type entityType, Guid id)
    {
        var (repo, method) = GetRepositoryAndMethod(entityType, nameof(IGenericRepository<BaseEntity>.SoftDeleteAsync));

        var task = (Task)method.Invoke(repo, new object[] { id })!;
        await task.ConfigureAwait(false);

        var resultProperty = task.GetType().GetProperty("Result")!;
        var deleted = (bool)resultProperty.GetValue(task)!;

        if (!deleted)
            return OperationResult.NotFound($"No se encontró {entityType.Name} con Id '{id}'.");

        return OperationResult.NoContent();
    }

    // ── Validaciones de negocio ───────────────────────────────────────

    private static List<string> ValidateDataAnnotations(object dto)
    {
        var context = new ValidationContext(dto);
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(dto, context, results, validateAllProperties: true);

        return results
            .Where(r => !string.IsNullOrEmpty(r.ErrorMessage))
            .Select(r => r.ErrorMessage!)
            .ToList();
    }

    private static List<string> ValidateEmptyStrings(object dto)
    {
        var errors = new List<string>();
        var props = dto.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var prop in props)
        {
            if (prop.PropertyType != typeof(string)) continue;

            var required = prop.GetCustomAttribute<RequiredAttribute>();
            if (required is null) continue;

            var value = prop.GetValue(dto) as string;
            if (value is not null && string.IsNullOrWhiteSpace(value))
            {
                errors.Add($"El campo '{prop.Name}' no puede estar vacío o contener solo espacios.");
            }
        }

        return errors;
    }

    private static List<string> ValidateEmptyStringsForUpdate(object dto)
    {
        var errors = new List<string>();
        var props = dto.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var prop in props)
        {
            if (prop.PropertyType != typeof(string)) continue;

            var value = prop.GetValue(dto) as string;
            // Solo validar si envió el campo (no es null) — pero es vacío o solo espacios
            if (value is not null && string.IsNullOrWhiteSpace(value))
            {
                errors.Add($"El campo '{prop.Name}' no puede estar vacío o contener solo espacios.");
            }
        }

        return errors;
    }

    private static bool HasAnyNonNullProperty(object dto)
    {
        var props = dto.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
        return props.Any(p => p.GetValue(dto) is not null);
    }

    /// <summary>
    /// Verifica que las propiedades que terminan en "Id" y son Guid 
    /// apunten a entidades que realmente existen en la base de datos.
    /// Ej: SucursalId → busca en IGenericRepository<Sucursal>
    /// </summary>
    private async Task<List<string>> ValidateForeignKeysAsync(object dto, Type ownerEntityType)
    {
        var errors = new List<string>();
        var props = dto.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

        // Mapa de nombre de FK a tipo de entidad referenciada
        var fkMap = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase)
        {
            ["SucursalId"] = typeof(Sucursal),
            ["CategoriaId"] = typeof(Categoria)
        };

        foreach (var prop in props)
        {
            if (!fkMap.TryGetValue(prop.Name, out var referencedEntityType)) continue;

            var value = prop.GetValue(dto);
            if (value is null) continue; // En update parcial, null = no se envió

            Guid fkId;
            if (value is Guid guidValue)
                fkId = guidValue;
            else
                continue;

            if (fkId == Guid.Empty)
            {
                errors.Add($"El campo '{prop.Name}' no puede ser un GUID vacío.");
                continue;
            }

            // Verificar que el registro referenciado existe
            var exists = await EntityExistsAsync(referencedEntityType, fkId);
            if (!exists)
            {
                errors.Add($"No existe {referencedEntityType.Name} con Id '{fkId}'.");
            }
        }

        return errors;
    }

    private async Task<bool> EntityExistsAsync(Type entityType, Guid id)
    {
        var entity = await FindEntityByIdAsync(entityType, id);
        return entity is not null;
    }

    // ── Helpers privados ──────────────────────────────────────────────

    private (object repo, MethodInfo method) GetRepositoryAndMethod(Type entityType, string methodName)
    {
        var repoInterfaceType = typeof(IGenericRepository<>).MakeGenericType(entityType);
        var repo = _serviceProvider.GetRequiredService(repoInterfaceType);

        var method = repoInterfaceType.GetMethod(methodName)
            ?? throw new InvalidOperationException($"Método '{methodName}' no encontrado en IGenericRepository<{entityType.Name}>.");

        return (repo, method);
    }

    private async Task<object?> FindEntityByIdAsync(Type entityType, Guid id)
    {
        var (repo, method) = GetRepositoryAndMethod(entityType, nameof(IGenericRepository<BaseEntity>.GetByIdAsync));

        var task = (Task)method.Invoke(repo, new object[] { id })!;
        await task.ConfigureAwait(false);

        var resultProperty = task.GetType().GetProperty("Result")!;
        return resultProperty.GetValue(task);
    }
}
