using System.ComponentModel.DataAnnotations;

namespace Generic_Crud.Entities.DTOs.Supervisor;

public class UpdateSupervisorDto
{
    [MaxLength(150)]
    public string? Nombre { get; set; }

    [MaxLength(200)]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    public string? Correo { get; set; }

    public Guid? SucursalId { get; set; }
}
