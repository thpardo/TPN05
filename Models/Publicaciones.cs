
namespace try_catch_poc.Models;

public class Publicaciones
{
    public int Id { get; set; }
    public int IdUsuario { get; set; }
    public string Titulo { get; set; }
    public string Descripcion { get; set; }
    public string Imagen { get; set; }
    public DateTime FechaPublicacion { get; set; }

    public Publicaciones (string titulo, string descripcion, string imagen, DateTime fechaPublicacion)
    {
        Titulo = titulo;
        Descripcion = descripcion;
        Imagen = imagen;
        FechaPublicacion = fechaPublicacion;
    }

}

