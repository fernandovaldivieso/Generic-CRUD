namespace Generic_Crud.Entities.DTOs.Categoria;

public class CategoriaDto
{
    public Guid Id { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
