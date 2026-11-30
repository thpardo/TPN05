using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TPN05.Models;
using try_catch_poc.Models;

namespace TPN05.Controllers;

public class HomeController : Controller
{
    private const string SessionUserKey = "NombreUsuario";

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
    
    public IActionResult Login(string NombreUsuario, string Contraseña)
    {
        BD bd = new BD();
        Usuarios usuario = bd.GetUsuario(NombreUsuario, Contraseña);
        if (usuario != null)
        {
            HttpContext.Session.SetString(SessionUserKey, usuario.NombreUsuario);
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

        ViewBag.NombreUsuario = nombreUsuario;
        return View("PaginaPrincipal");
    }

    public IActionResult Register(string NombreUsuario, string Contraseña, string Nombre, string Apellido, string TipoUsuario)
    {
        if (NombreUsuario == null || Contraseña == null || Nombre == null || Apellido == null || TipoUsuario == null)
        {
            ViewBag.ErrorMessage = "Todos los campos son obligatorios.";
            return View("Registrar");
        }
        int existingUserCount;
        BD bd = new BD();
        Usuarios usuario = new Usuarios
        {
            NombreUsuario = NombreUsuario,
            Contraseña = Contraseña,
            Nombre = Nombre,
            Apellido = Apellido,
        };
        existingUserCount = bd.VerificarUsuarioExistente(NombreUsuario);
        if (existingUserCount > 0)
        {
            ViewBag.ErrorMessage = "El nombre de usuario ya está en uso. Por favor, elige otro.";
            return View("Registrar");
        }
        bd.RegistrarUsuario(usuario);
        return View("PaginaPrincipal");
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
    public IActionResult CrearPublicacion(string Titulo, string Descripcion, string Imagen)
    {
        Publicaciones publicacion = new Publicaciones(bd.ObtenerIdPublicaciones(), Titulo, Descripcion, Imagen, DateTime.Now);
        publicacion.IdUsuario = (int)HttpContext.Session.GetInt32("nombreUsuario");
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

