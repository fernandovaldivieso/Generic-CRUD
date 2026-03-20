using System.ComponentModel.DataAnnotations;

namespace Generic_Crud.Entities.DTOs.Supervisor;

public class CreateSupervisorDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [MaxLength(200)]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El SucursalId es obligatorio.")]
    public Guid SucursalId { get; set; }
}
