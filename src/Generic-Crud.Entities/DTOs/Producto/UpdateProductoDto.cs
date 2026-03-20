using System.ComponentModel.DataAnnotations;

namespace Generic_Crud.Entities.DTOs.Producto;

public class UpdateProductoDto
{
    [MaxLength(200)]
    public string? Nombre { get; set; }

    public Guid? CategoriaId { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")]
    public decimal? Precio { get; set; }

    public bool? Activo { get; set; }
}
