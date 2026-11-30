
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

    public bool UsuarioExiste(string NombreUsuario)
    {
        using (var connection = ObtenerConexion())
        {
            string query = @"SELECT CAST(CASE WHEN EXISTS (
                                 SELECT 1
                                 FROM Usuarios
                                 WHERE NombreUsuario = @NombreUsuario
                             ) THEN 1 ELSE 0 END AS bit)";

            return connection.ExecuteScalar<bool>(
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

    public List<Publicaciones> ObtenerPublicacionesPaginadas(int desde, int idUsuario, int cantidad = 10)
    {
        using (var connection = ObtenerConexion())
        {
            string query = @"SELECT P.*, U.NombreUsuario,
                                    (SELECT COUNT(*)
                                     FROM PublicacionesMeGusta M
                                     WHERE M.[IdPublicación] = P.Id) AS CantidadMeGusta,
                                    CAST(CASE WHEN EXISTS (
                                        SELECT 1
                                        FROM PublicacionesMeGusta M
                                        WHERE M.[IdPublicación] = P.Id
                                        AND M.IdUsuario = @IdUsuario
                                    ) THEN 1 ELSE 0 END AS bit) AS LeGustaAlUsuario
                             FROM Publicaciones P
                             INNER JOIN Usuarios U ON P.IdUsuario = U.Id
                             ORDER BY P.FechaPublicacion DESC
                             OFFSET @Desplazamiento ROWS
                             FETCH NEXT @Cantidad ROWS ONLY";

            return connection.Query<Publicaciones>(
                query,
                new { Desplazamiento = desde, Cantidad = cantidad, IdUsuario = idUsuario }
            ).ToList();
        }
    }

    public bool ExistePublicacion(int idPublicacion)
    {
        using (var connection = ObtenerConexion())
        {
            string query = @"SELECT COUNT(*)
                             FROM Publicaciones
                             WHERE Id = @idPublicacion";

            return connection.ExecuteScalar<int>(query, new { idPublicacion }) > 0;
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

    public int ObtenerCantidadMeGusta(int idPublicacion)
    {
        using (var connection = ObtenerConexion())
        {
            string query = @"SELECT COUNT(*)
                             FROM PublicacionesMeGusta
                             WHERE [IdPublicación] = @idPublicacion";

            return connection.ExecuteScalar<int>(query, new { idPublicacion });
        }
    }

    public Comentarios AgregarComentario(int idPublicacion, int idUsuario, string texto)
    {
        using (var connection = ObtenerConexion())
        {
            string insertar = @"INSERT INTO Comentarios
                             (IdPublicacion, IdUsuarioComenta, Texto, FechaComentario)
                             OUTPUT INSERTED.Id
                             VALUES
                             (@idPublicacion, @idUsuario, @texto, GETDATE())";

            int idComentario = connection.QuerySingle<int>(
                insertar,
                new { idPublicacion, idUsuario, texto }
            );

            string query = @"SELECT C.*, U.NombreUsuario
                             FROM Comentarios C
                             INNER JOIN Usuarios U ON C.IdUsuarioComenta = U.Id
                             WHERE C.Id = @idComentario";

            return connection.QuerySingle<Comentarios>(
                query,
                new { idComentario }
            );
        }
    }

    public List<Comentarios> ObtenerComentarios(int idPublicacion)
    {
        using (var connection = ObtenerConexion())
        {
            string query = @"SELECT C.*, U.NombreUsuario
                             FROM Comentarios C
                             INNER JOIN Usuarios U ON C.IdUsuarioComenta = U.Id
                             WHERE C.IdPublicacion = @idPublicacion
                             ORDER BY C.FechaComentario ASC";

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
