using System.ComponentModel.DataAnnotations;

namespace Generic_Crud.Entities.Models;

public class Proveedor : BaseEntity
{
    [Required]
    [MaxLength(200)]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Telefono { get; set; }

    [Required]
    [MaxLength(200)]
    [EmailAddress]
    public string Correo { get; set; } = string.Empty;
}
