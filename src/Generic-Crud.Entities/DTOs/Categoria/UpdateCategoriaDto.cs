using System.ComponentModel.DataAnnotations;

namespace Generic_Crud.Entities.DTOs.Categoria;

public class UpdateCategoriaDto
{
    [MaxLength(300)]
    public string? Descripcion { get; set; }

    [MaxLength(50)]
    public string? Codigo { get; set; }
}
