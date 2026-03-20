using System.ComponentModel.DataAnnotations;

namespace Generic_Crud.Entities.DTOs.Sucursal;

public class CreateSucursalDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ubicación es obligatoria.")]
    [MaxLength(250)]
    public string Ubicacion { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;
}
