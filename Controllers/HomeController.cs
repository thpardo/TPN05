using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TPN05.Models;
using try_catch_poc.Models;

namespace TPN05.Controllers;

public class HomeController : Controller
{
    private const string SessionUserKey = "NombreUsuario";
    private const string SessionIdKey = "IdUsuario";

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(string NombreUsuario, string Contraseña)
    {
        BD bd = new BD();
        Usuarios usuario = bd.GetUsuario(NombreUsuario, Contraseña);
        if (usuario != null)
        {
            HttpContext.Session.SetString(SessionUserKey, usuario.NombreUsuario);
            HttpContext.Session.SetInt32(SessionIdKey, usuario.Id);
            return RedirectToAction(nameof(Bienvenida));
        }
        else
        {
            ViewBag.ErrorMessage = "Nombre de usuario o contraseña incorrectos.";
            return View("Index");
        }

    }

    public IActionResult Bienvenida()
    {
        var nombreUsuario = HttpContext.Session.GetString(SessionUserKey);
        if (string.IsNullOrEmpty(nombreUsuario))
        {
            return RedirectToAction(nameof(Index));
        }

        return RedirectToAction(nameof(PaginaPrincipal));
    }

    public IActionResult PaginaPrincipal()
    {
        var nombreUsuario = HttpContext.Session.GetString(SessionUserKey);
        int? idUsuario = HttpContext.Session.GetInt32(SessionIdKey);
        if (string.IsNullOrEmpty(nombreUsuario) || idUsuario == null)
        {
            return RedirectToAction(nameof(Index));
        }

        BD bd = new BD();
        ViewBag.NombreUsuario = nombreUsuario;
        var publicaciones = bd.ObtenerPublicacionesPaginadas(0, idUsuario.Value);
        foreach (var publicacion in publicaciones)
        {
            publicacion.Comentarios = bd.ObtenerComentarios(publicacion.Id);
        }

        ViewBag.Publicaciones = publicaciones;
        return View("PaginaPrincipal");
    }

    [HttpGet]
    public IActionResult ObtenerMas(int desde = 10)
    {
        int? idUsuario = HttpContext.Session.GetInt32(SessionIdKey);
        if (idUsuario == null)
        {
            return Unauthorized();
        }

        if (desde < 0 || desde % 10 != 0)
        {
            return BadRequest();
        }

        var publicaciones = bd.ObtenerPublicacionesPaginadas(desde, idUsuario.Value, 11);
        var hayMas = publicaciones.Count > 10;
        if (hayMas)
        {
            publicaciones.RemoveAt(10);
        }

        foreach (var publicacion in publicaciones)
        {
            publicacion.Comentarios = bd.ObtenerComentarios(publicacion.Id);
        }

        return Json(new { publicaciones, hayMas });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DarMeGusta(int idPublicacion)
    {
        int? idUsuario = HttpContext.Session.GetInt32(SessionIdKey);
        if (idUsuario == null)
        {
            return Unauthorized();
        }

        if (idPublicacion <= 0)
        {
            return BadRequest();
        }

        if (!bd.ExistePublicacion(idPublicacion))
        {
            return NotFound();
        }

        bool meGusta = bd.DarMeGusta(idPublicacion, idUsuario.Value);
        int cantidad = bd.ObtenerCantidadMeGusta(idPublicacion);
        return Json(new { meGusta, cantidad });
    }

    [HttpGet]
    public IActionResult IrARegistrar()
    {
        return View("Registrar");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(string NombreUsuario, string Contraseña, string Nombre, string Apellido)
    {
        if (string.IsNullOrWhiteSpace(NombreUsuario)
            || string.IsNullOrWhiteSpace(Contraseña)
            || string.IsNullOrWhiteSpace(Nombre)
            || string.IsNullOrWhiteSpace(Apellido))
        {
            ViewBag.ErrorMessage = "Todos los campos son obligatorios.";
            return View("Registrar");
        }

        NombreUsuario = NombreUsuario.Trim();
        Nombre = Nombre.Trim();
        Apellido = Apellido.Trim();

        if (NombreUsuario.Length > 50 || Contraseña.Length > 50
            || Nombre.Length > 50 || Apellido.Length > 50)
        {
            ViewBag.ErrorMessage = "Cada campo admite hasta 50 caracteres.";
            return View("Registrar");
        }

        BD bd = new BD();
        if (bd.UsuarioExiste(NombreUsuario))
        {
            ViewBag.ErrorMessage = "El nombre de usuario ya está en uso. Por favor, elige otro.";
            return View("Registrar");
        }

        Usuarios usuario = new Usuarios
        {
            NombreUsuario = NombreUsuario,
            Contraseña = Contraseña,
            Nombre = Nombre,
            Apellido = Apellido,
        };

        bd.RegistrarUsuario(usuario);
        Usuarios usuarioRegistrado = bd.GetUsuario(NombreUsuario, Contraseña);
        if (usuarioRegistrado == null)
        {
            ViewBag.ErrorMessage = "No se pudo iniciar sesión después del registro.";
            return View("Registrar");
        }

        HttpContext.Session.SetString(SessionUserKey, usuarioRegistrado.NombreUsuario);
        HttpContext.Session.SetInt32(SessionIdKey, usuarioRegistrado.Id);
        return RedirectToAction(nameof(PaginaPrincipal));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AgregarComentario(int idPublicacion, string texto)
    {
        int? idUsuario = HttpContext.Session.GetInt32(SessionIdKey);
        if (idUsuario == null)
        {
            return Unauthorized();
        }

        if (idPublicacion <= 0 || !bd.ExistePublicacion(idPublicacion))
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(texto))
        {
            return BadRequest(new { mensaje = "El comentario no puede estar vacío." });
        }

        Comentarios comentario = bd.AgregarComentario(idPublicacion, idUsuario.Value, texto.Trim());
        return Json(comentario);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index");
    }

    BD bd = new BD();


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CrearPublicacion(string Titulo, string Descripcion, string Imagen)
    {
        int? idUsuario = HttpContext.Session.GetInt32(SessionIdKey);
        if (idUsuario == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (string.IsNullOrWhiteSpace(Titulo)
            || string.IsNullOrWhiteSpace(Descripcion)
            || string.IsNullOrWhiteSpace(Imagen))
        {
            ViewBag.ErrorMessage = "Completa todos los campos para publicar.";
            return View("CrearPublicacion");
        }

        if (Titulo.Length > 200 || Imagen.Length > 500)
        {
            ViewBag.ErrorMessage = "El título admite hasta 200 caracteres y la imagen hasta 500.";
            return View("CrearPublicacion");
        }

        Publicaciones publicacion = new Publicaciones(Titulo, Descripcion, Imagen, DateTime.Now);
        publicacion.IdUsuario = idUsuario.Value;
        publicacion.FechaPublicacion = DateTime.Now;

        bd.CrearPublicacion(publicacion);

        return RedirectToAction("PaginaPrincipal");
    }

    public IActionResult IrACrear()
    {
        
        var nombreUsuario = HttpContext.Session.GetString(SessionUserKey);
        if (string.IsNullOrEmpty(nombreUsuario))
        {
            return RedirectToAction(nameof(Index));
        }
        return View("CrearPublicacion");
    }
}

