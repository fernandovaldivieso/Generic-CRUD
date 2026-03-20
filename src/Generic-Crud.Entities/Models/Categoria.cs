using System.ComponentModel.DataAnnotations;

namespace Generic_Crud.Entities.Models;

public class Categoria : BaseEntity
{
    [Required]
    [MaxLength(300)]
    public string Descripcion { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Codigo { get; set; } = string.Empty;
}
