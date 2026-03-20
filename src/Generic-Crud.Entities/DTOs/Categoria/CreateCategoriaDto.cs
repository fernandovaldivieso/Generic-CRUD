using System.ComponentModel.DataAnnotations;

namespace Generic_Crud.Entities.DTOs.Categoria;

public class CreateCategoriaDto
{
    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [MaxLength(300)]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código es obligatorio.")]
    [MaxLength(50)]
    public string Codigo { get; set; } = string.Empty;
}
