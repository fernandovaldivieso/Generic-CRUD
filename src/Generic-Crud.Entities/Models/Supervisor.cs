using System.ComponentModel.DataAnnotations;

namespace Generic_Crud.Entities.Models;

public class Supervisor : BaseEntity
{
    [Required]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    [EmailAddress]
    public string Correo { get; set; } = string.Empty;

    [Required]
    public Guid SucursalId { get; set; }
}
