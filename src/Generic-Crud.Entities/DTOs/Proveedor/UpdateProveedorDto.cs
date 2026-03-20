using System.ComponentModel.DataAnnotations;

namespace Generic_Crud.Entities.DTOs.Proveedor;

public class UpdateProveedorDto
{
    [MaxLength(200)]
    public string? Nombre { get; set; }

    [MaxLength(20)]
    public string? Telefono { get; set; }

    [MaxLength(200)]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    public string? Correo { get; set; }
}
