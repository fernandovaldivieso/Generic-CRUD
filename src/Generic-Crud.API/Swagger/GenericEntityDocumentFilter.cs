using Generic_Crud.Entities.Metadata;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Generic_Crud.API.Swagger;

/// <summary>
/// Genera en Swagger los schemas y paths concretos para cada entidad registrada,
/// para que el usuario vea el cuerpo esperado en cada operación.
/// </summary>
public class GenericEntityDocumentFilter : IDocumentFilter
{
    private readonly IEntityMetadataProvider _metadataProvider;

    public GenericEntityDocumentFilter(IEntityMetadataProvider metadataProvider)
    {
        _metadataProvider = metadataProvider;
    }

    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        var allMetadata = _metadataProvider.GetAll();

        foreach (var (entityName, metadata) in allMetadata)
        {
            // Registrar schemas para Create, Update y Read DTOs
            var createSchemaName = metadata.CreateDtoType.Name;
            var updateSchemaName = metadata.UpdateDtoType.Name;
            var readSchemaName = metadata.ReadDtoType.Name;

            if (!swaggerDoc.Components.Schemas.ContainsKey(createSchemaName))
                swaggerDoc.Components.Schemas[createSchemaName] = GenerateSchema(metadata.CreateDtoType);

            if (!swaggerDoc.Components.Schemas.ContainsKey(updateSchemaName))
                swaggerDoc.Components.Schemas[updateSchemaName] = GenerateSchema(metadata.UpdateDtoType);

            if (!swaggerDoc.Components.Schemas.ContainsKey(readSchemaName))
                swaggerDoc.Components.Schemas[readSchemaName] = GenerateSchema(metadata.ReadDtoType);
        }
    }

    private static OpenApiSchema GenerateSchema(Type type)
    {
        var schema = new OpenApiSchema
        {
            Type = "object",
            Properties = new Dictionary<string, OpenApiSchema>()
        };

        var required = new HashSet<string>();

        foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            var propSchema = GetPropertySchema(prop.PropertyType);
            schema.Properties[CamelCase(prop.Name)] = propSchema;

            if (prop.GetCustomAttribute<RequiredAttribute>() is not null)
                required.Add(CamelCase(prop.Name));
        }

        if (required.Count > 0)
            schema.Required = required;

        return schema;
    }

    private static OpenApiSchema GetPropertySchema(Type type)
    {
        var underlying = Nullable.GetUnderlyingType(type) ?? type;

        if (underlying == typeof(string))
            return new OpenApiSchema { Type = "string", Nullable = type != underlying };

        if (underlying == typeof(int) || underlying == typeof(long))
            return new OpenApiSchema { Type = "integer", Format = underlying == typeof(long) ? "int64" : "int32", Nullable = type != underlying };

        if (underlying == typeof(decimal) || underlying == typeof(double) || underlying == typeof(float))
            return new OpenApiSchema { Type = "number", Format = "double", Nullable = type != underlying };

        if (underlying == typeof(bool))
            return new OpenApiSchema { Type = "boolean", Nullable = type != underlying };

        if (underlying == typeof(Guid))
            return new OpenApiSchema { Type = "string", Format = "uuid", Nullable = type != underlying };

        if (underlying == typeof(DateTime) || underlying == typeof(DateTimeOffset))
            return new OpenApiSchema { Type = "string", Format = "date-time", Nullable = type != underlying };

        return new OpenApiSchema { Type = "string" };
    }

    private static string CamelCase(string name)
        => string.IsNullOrEmpty(name) ? name : char.ToLowerInvariant(name[0]) + name[1..];
}
