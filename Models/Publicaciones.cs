
namespace try_catch_poc.Models;

public class Publicaciones
{
    public int Id { get; set; }
    public int IdUsuario { get; set; }
    public string Titulo { get; set; }
    public string Descripcion { get; set; }
    public string Imagen { get; set; }
    public DateTime FechaPublicacion { get; set; }
    public int CantidadMeGusta { get; set; }
    public bool LeGustaAlUsuario { get; set; }
    public List<Comentarios> Comentarios { get; set; } = new();

    // No es columna de la tabla: viene del JOIN con Usuarios para mostrar quién publicó
    public string NombreUsuario { get; set; }

    // Dapper necesita un constructor vacío para armar los objetos al hacer SELECT
    public Publicaciones() { }

    public Publicaciones (string titulo, string descripcion, string imagen, DateTime fechaPublicacion)
    {
        Titulo = titulo;
        Descripcion = descripcion;
        Imagen = imagen;
        FechaPublicacion = fechaPublicacion;
    }

}

