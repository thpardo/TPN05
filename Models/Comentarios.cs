
namespace try_catch_poc.Models;

public class Comentarios
{
    public int Id { get; set; }
    public int IdPublicacion { get; set; }
    public int IdUsuarioComenta { get; set; }
    public string Texto { get; set; }
    public DateTime FechaComentario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
}
