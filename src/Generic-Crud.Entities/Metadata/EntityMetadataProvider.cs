using Generic_Crud.Entities.DTOs.Categoria;
using Generic_Crud.Entities.DTOs.Producto;
using Generic_Crud.Entities.DTOs.Proveedor;
using Generic_Crud.Entities.DTOs.Sucursal;
using Generic_Crud.Entities.DTOs.Supervisor;
using Generic_Crud.Entities.Models;

namespace Generic_Crud.Entities.Metadata;

public class EntityMetadataProvider : IEntityMetadataProvider
{
    private readonly Dictionary<string, EntityMetadata> _registry = new(StringComparer.OrdinalIgnoreCase)
    {
        ["sucursal"] = new EntityMetadata
        {
            EntityType = typeof(Sucursal),
            ReadDtoType = typeof(SucursalDto),
            CreateDtoType = typeof(CreateSucursalDto),
            UpdateDtoType = typeof(UpdateSucursalDto)
        },
        ["supervisor"] = new EntityMetadata
        {
            EntityType = typeof(Supervisor),
            ReadDtoType = typeof(SupervisorDto),
            CreateDtoType = typeof(CreateSupervisorDto),
            UpdateDtoType = typeof(UpdateSupervisorDto)
        },
        ["producto"] = new EntityMetadata
        {
            EntityType = typeof(Producto),
            ReadDtoType = typeof(ProductoDto),
            CreateDtoType = typeof(CreateProductoDto),
            UpdateDtoType = typeof(UpdateProductoDto)
        },
        ["categoria"] = new EntityMetadata
        {
            EntityType = typeof(Categoria),
            ReadDtoType = typeof(CategoriaDto),
            CreateDtoType = typeof(CreateCategoriaDto),
            UpdateDtoType = typeof(UpdateCategoriaDto)
        },
        ["proveedor"] = new EntityMetadata
        {
            EntityType = typeof(Proveedor),
            ReadDtoType = typeof(ProveedorDto),
            CreateDtoType = typeof(CreateProveedorDto),
            UpdateDtoType = typeof(UpdateProveedorDto)
        }
    };

    public EntityMetadata? GetMetadata(string entityName)
        => _registry.TryGetValue(entityName, out var metadata) ? metadata : null;

    public IReadOnlyDictionary<string, EntityMetadata> GetAll()
        => _registry;
}
