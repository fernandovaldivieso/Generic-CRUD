using System.ComponentModel.DataAnnotations;

namespace Generic_Crud.Entities.Models;

public class Sucursal : BaseEntity
{
    [Required]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Ubicacion { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;
}
