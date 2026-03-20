namespace Generic_Crud.Entities.Metadata;

public class EntityMetadata
{
    /// <summary>Tipo de la entidad de dominio (ej: Sucursal)</summary>
    public Type EntityType { get; set; } = null!;

    /// <summary>DTO de lectura (ej: SucursalDto)</summary>
    public Type ReadDtoType { get; set; } = null!;

    /// <summary>DTO de creación (ej: CreateSucursalDto)</summary>
    public Type CreateDtoType { get; set; } = null!;

    /// <summary>DTO de actualización (ej: UpdateSucursalDto)</summary>
    public Type UpdateDtoType { get; set; } = null!;
}
