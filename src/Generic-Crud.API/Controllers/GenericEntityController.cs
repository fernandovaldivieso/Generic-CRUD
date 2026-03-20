using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text.Json;
using Generic_Crud.BusinessLogic.Services;
using Generic_Crud.Entities.Common;
using Generic_Crud.Entities.Metadata;
using Microsoft.AspNetCore.Mvc;

namespace Generic_Crud.API.Controllers;

[ApiController]
[Route("api/entity/{entityName}")]
public class GenericEntityController : ControllerBase
{
    private readonly IGenericService _service;
    private readonly IEntityMetadataProvider _metadataProvider;

    public GenericEntityController(IGenericService service, IEntityMetadataProvider metadataProvider)
    {
        _service = service;
        _metadataProvider = metadataProvider;
    }

    /// <summary>Obtener la estructura del DTO según la operación (create, update, read).</summary>
    [HttpGet("schema")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public IActionResult GetSchema(string entityName, [FromQuery] string operation = "create")
    {
        var metadata = _metadataProvider.GetMetadata(entityName);
        if (metadata is null)
            return StatusCode(400, ApiResponse.BadRequest($"Entidad '{entityName}' no registrada."));

        var dtoType = operation.ToLowerInvariant() switch
        {
            "create" => metadata.CreateDtoType,
            "update" => metadata.UpdateDtoType,
            "read"   => metadata.ReadDtoType,
            _ => null
        };

        if (dtoType is null)
            return StatusCode(400, ApiResponse.BadRequest(
                $"Operación '{operation}' no válida. Use: create, update, read."));

        var properties = dtoType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var fields = new List<object>();
        var template = new Dictionary<string, object?>();

        foreach (var prop in properties)
        {
            var key = char.ToLowerInvariant(prop.Name[0]) + prop.Name[1..];
            template[key] = GetDefaultValue(prop.PropertyType);

            var field = new Dictionary<string, object>
            {
                ["name"] = key,
                ["type"] = GetFriendlyTypeName(prop.PropertyType),
                ["required"] = prop.GetCustomAttribute<RequiredAttribute>() is not null
            };

            var validations = new List<string>();

            var required = prop.GetCustomAttribute<RequiredAttribute>();
            if (required is not null)
                validations.Add(required.ErrorMessage ?? "Campo requerido.");

            var maxLength = prop.GetCustomAttribute<MaxLengthAttribute>();
            if (maxLength is not null)
            {
                field["maxLength"] = maxLength.Length;
                validations.Add($"Máximo {maxLength.Length} caracteres.");
            }

            var range = prop.GetCustomAttribute<RangeAttribute>();
            if (range is not null)
            {
                field["min"] = range.Minimum;
                field["max"] = range.Maximum;
                validations.Add(range.ErrorMessage ?? $"Valor entre {range.Minimum} y {range.Maximum}.");
            }

            var email = prop.GetCustomAttribute<EmailAddressAttribute>();
            if (email is not null)
                validations.Add(email.ErrorMessage ?? "Debe ser un correo electrónico válido.");

            if (validations.Count > 0)
                field["validations"] = validations;

            fields.Add(field);
        }

        var result = new { template, fields };

        return StatusCode(200, ApiResponse<object>.Ok(result,
            $"Schema y template de {operation} para '{entityName}'."));
    }

    /// <summary>Obtener todos los registros de una entidad.</summary>
    [HttpGet]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> GetAll(string entityName)
    {
        var metadata = _metadataProvider.GetMetadata(entityName);
        if (metadata is null)
            return StatusCode(400, ApiResponse.BadRequest($"Entidad '{entityName}' no registrada."));

        var result = await _service.GetAllAsync(metadata.ReadDtoType, metadata.EntityType);
        var response = ApiResponse<IEnumerable<object>>.FromResult(result);
        return StatusCode(response.StatusCode, response);
    }

    /// <summary>Obtener un registro por Id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> GetById(string entityName, Guid id)
    {
        var metadata = _metadataProvider.GetMetadata(entityName);
        if (metadata is null)
            return StatusCode(400, ApiResponse.BadRequest($"Entidad '{entityName}' no registrada."));

        var result = await _service.GetByIdAsync(metadata.ReadDtoType, metadata.EntityType, id);
        var response = ApiResponse<object>.FromResult(result);
        return StatusCode(response.StatusCode, response);
    }

    /// <summary>Crear un nuevo registro.</summary>
    [HttpPost]
    [ProducesResponseType(201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(422)]
    public async Task<IActionResult> Create(string entityName, [FromBody] JsonElement body)
    {
        var metadata = _metadataProvider.GetMetadata(entityName);
        if (metadata is null)
            return StatusCode(400, ApiResponse.BadRequest($"Entidad '{entityName}' no registrada."));

        // Detectar body vacío
        if (body.ValueKind == JsonValueKind.Undefined || body.ValueKind == JsonValueKind.Null)
            return StatusCode(400, ApiResponse.BadRequest("El cuerpo de la petición es requerido."));

        if (body.ValueKind == JsonValueKind.Object && body.EnumerateObject().Count() == 0)
            return StatusCode(400, ApiResponse.BadRequest("El cuerpo de la petición no puede estar vacío."));

        var dto = DeserializeBody(body, metadata.CreateDtoType);
        if (dto is null)
            return StatusCode(400, ApiResponse.BadRequest("El cuerpo de la petición tiene un formato JSON inválido."));

        // Las validaciones ahora se hacen en el servicio
        var result = await _service.AddAsync(metadata.CreateDtoType, metadata.ReadDtoType, metadata.EntityType, dto);
        var response = ApiResponse<object>.FromResult(result);
        return StatusCode(response.StatusCode, response);
    }

    /// <summary>Actualizar parcialmente un registro por Id.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(422)]
    public async Task<IActionResult> Update(string entityName, Guid id, [FromBody] JsonElement body)
    {
        var metadata = _metadataProvider.GetMetadata(entityName);
        if (metadata is null)
            return StatusCode(400, ApiResponse.BadRequest($"Entidad '{entityName}' no registrada."));

        // Detectar body vacío
        if (body.ValueKind == JsonValueKind.Undefined || body.ValueKind == JsonValueKind.Null)
            return StatusCode(400, ApiResponse.BadRequest("El cuerpo de la petición es requerido."));

        if (body.ValueKind == JsonValueKind.Object && body.EnumerateObject().Count() == 0)
            return StatusCode(400, ApiResponse.BadRequest("Debe enviar al menos un campo para actualizar."));

        var dto = DeserializeBody(body, metadata.UpdateDtoType);
        if (dto is null)
            return StatusCode(400, ApiResponse.BadRequest("El cuerpo de la petición tiene un formato JSON inválido."));

        // Las validaciones ahora se hacen en el servicio
        var result = await _service.UpdateAsync(metadata.UpdateDtoType, metadata.EntityType, id, dto);

        if (result.IsSuccess)
            return StatusCode(204, ApiResponse.FromResult(result));

        var response = ApiResponse.FromResult(result);
        return StatusCode(response.StatusCode, response);
    }

    /// <summary>Eliminar (soft delete) un registro por Id.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Delete(string entityName, Guid id)
    {
        var metadata = _metadataProvider.GetMetadata(entityName);
        if (metadata is null)
            return StatusCode(400, ApiResponse.BadRequest($"Entidad '{entityName}' no registrada."));

        var result = await _service.DeleteAsync(metadata.EntityType, id);

        if (result.IsSuccess)
            return StatusCode(200, new ApiResponse
            {
                Success = true,
                StatusCode = 200,
                Message = $"{entityName} eliminado correctamente."
            });

        var response = ApiResponse.FromResult(result);
        return StatusCode(response.StatusCode, response);
    }

    // ── Helpers ───────────────────────────────────────────────────────

    private static object? DeserializeBody(JsonElement body, Type targetType)
    {
        try
        {
            var json = body.GetRawText();
            return JsonSerializer.Deserialize(json, targetType, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch
        {
            return null;
        }
    }

    private static object? GetDefaultValue(Type type)
    {
        var underlying = Nullable.GetUnderlyingType(type);
        var baseType = underlying ?? type;

        if (baseType == typeof(string))   return "string";
        if (baseType == typeof(int))      return 0;
        if (baseType == typeof(long))     return 0;
        if (baseType == typeof(decimal))  return 0.0;
        if (baseType == typeof(double))   return 0.0;
        if (baseType == typeof(float))    return 0.0;
        if (baseType == typeof(bool))     return false;
        if (baseType == typeof(Guid))     return "00000000-0000-0000-0000-000000000000";
        if (baseType == typeof(DateTime)) return "2026-01-01T00:00:00";

        return null;
    }

    private static string GetFriendlyTypeName(Type type)
    {
        var underlying = Nullable.GetUnderlyingType(type);
        var baseType = underlying ?? type;

        var name = baseType switch
        {
            _ when baseType == typeof(string)   => "string",
            _ when baseType == typeof(int)      => "integer",
            _ when baseType == typeof(long)     => "long",
            _ when baseType == typeof(decimal)  => "decimal",
            _ when baseType == typeof(double)   => "double",
            _ when baseType == typeof(float)    => "float",
            _ when baseType == typeof(bool)     => "boolean",
            _ when baseType == typeof(Guid)     => "guid",
            _ when baseType == typeof(DateTime) => "datetime",
            _ => baseType.Name.ToLowerInvariant()
        };

        return underlying is not null ? $"{name}?" : name;
    }
}
