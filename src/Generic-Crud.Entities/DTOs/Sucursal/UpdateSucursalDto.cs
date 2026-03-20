using System.ComponentModel.DataAnnotations;

namespace Generic_Crud.Entities.DTOs.Sucursal;

public class UpdateSucursalDto
{
    [MaxLength(150)]
    public string? Nombre { get; set; }

    [MaxLength(250)]
    public string? Ubicacion { get; set; }

    public bool? Activo { get; set; }
}
