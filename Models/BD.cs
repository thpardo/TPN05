
using Microsoft.Data.SqlClient;
using Dapper;

namespace try_catch_poc.Models;

public class BD
{
    private string _connectionString = @"Server=localhost\SQLEXPRESS;Database=DBRedSocial;
    Integrated Security=True;TrustServerCertificate=True;";
    private SqlConnection ObtenerConexion()
    {
        return new SqlConnection(_connectionString);
    }

    public Usuarios GetUsuario(string NombreUsuario, string Contraseña)
    {
        using (var connection = ObtenerConexion())
        {
            string query = @"SELECT * FROM Usuarios
                             WHERE NombreUsuario = @NombreUsuario
                             AND Contraseña = @Contraseña";

            return connection.QueryFirstOrDefault<Usuarios>(
                query, new { NombreUsuario, Contraseña });
        }
    }

    public void RegistrarUsuario(Usuarios usuario)
    {
        using (var connection = ObtenerConexion())
        {
            string query = @"INSERT INTO Usuarios
                             (NombreUsuario, Contraseña, Nombre, Apellido)
                             VALUES
                             (@NombreUsuario, @Contraseña, @Nombre, @Apellido)";

            connection.Execute(query, usuario);
        }
    }

    public int VerificarUsuarioExistente(string NombreUsuario)
    {
        using (var connection = ObtenerConexion())
        {
            string query = @"SELECT COUNT(*)
                             FROM Usuarios
                             WHERE NombreUsuario = @NombreUsuario";

            return connection.ExecuteScalar<int>(
                query,
                new { NombreUsuario }
            );
        }
    }
    public void CrearPublicacion(Publicaciones publicacion)
    {
        using (var connection = ObtenerConexion())
        {
            string query = @"INSERT INTO Publicaciones
                             (IdUsuario, Titulo, Descripcion, Imagen, FechaPublicacion)
                             VALUES
                             (@IdUsuario, @Titulo, @Descripcion, @Imagen, @FechaPublicacion)";

            connection.Execute(query, publicacion);
        }
    }

    public List<Publicaciones> ObtenerPublicaciones()
    {
        using (var connection = ObtenerConexion())
        {
            string query = @"SELECT * FROM Publicaciones
                             ORDER BY FechaPublicacion DESC";

            return connection.Query<Publicaciones>(query).ToList();
        }
    }

    public List<Publicaciones> ObtenerPublicacionesPaginadas(int pagina)
    {
        using (var connection = ObtenerConexion())
        {
            int cantidad = 10;
            int desplazamiento = (pagina - 1) * cantidad;

            string query = @"SELECT * FROM Publicaciones
                             ORDER BY FechaPublicacion DESC
                             OFFSET @Desplazamiento ROWS
                             FETCH NEXT @Cantidad ROWS ONLY";

            return connection.Query<Publicaciones>(
                query,
                new { Desplazamiento = desplazamiento, Cantidad = cantidad }
            ).ToList();
        }
    }

    public bool DarMeGusta(int idPublicacion, int idUsuario)
    {
        using (var connection = ObtenerConexion())
        {
            string verificar = @"SELECT COUNT(*)
                                 FROM PublicacionesMeGusta
                                 WHERE IdPublicación = @idPublicacion
                                 AND IdUsuario = @idUsuario";

            int existe = connection.ExecuteScalar<int>(
                verificar,
                new { idPublicacion, idUsuario }
            );

            if (existe > 0)
            {
                string eliminar = @"DELETE FROM PublicacionesMeGusta
                                    WHERE IdPublicación = @idPublicacion
                                    AND IdUsuario = @idUsuario";

                connection.Execute(eliminar, new { idPublicacion, idUsuario });
                return false;
            }
            else
            {
                string insertar = @"INSERT INTO PublicacionesMeGusta
                                    (IdPublicación, IdUsuario)
                                    VALUES (@idPublicacion, @idUsuario)";

                connection.Execute(insertar, new { idPublicacion, idUsuario });
                return true;
            }
        }
    }
    public void AgregarComentario(int idPublicacion, int idUsuario, string texto)
    {
        using (var connection = ObtenerConexion())
        {
            string query = @"INSERT INTO Comentarios
                             (IdPublicacion, IdUsuarioComenta, Texto, FechaComentario)
                             VALUES
                             (@idPublicacion, @idUsuario, @texto, GETDATE())";

            connection.Execute(
                query,
                new { idPublicacion, idUsuario, texto }
            );
        }
    }

    public List<Comentarios> ObtenerComentarios(int idPublicacion)
    {
        using (var connection = ObtenerConexion())
        {
            string query = @"SELECT * FROM Comentarios
                             WHERE IdPublicacion = @idPublicacion
                             ORDER BY FechaComentario ASC";

            return connection.Query<Comentarios>(
                query,
                new { idPublicacion }
            ).ToList();
        }
    }
    public int ObtenerIdPublicaciones()
    {
        using (var connection = ObtenerConexion())
        {
            string query = @"SELECT COUNT(*) + 1 FROM Publicaciones";
            return connection.ExecuteScalar<int>(query);
        }
    }
}
