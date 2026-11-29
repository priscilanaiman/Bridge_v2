using Microsoft.AspNetCore.Mvc;
using Bridge.Models;

namespace Bridge.Controllers;

public class SesionesController : Controller
{
    private BD _bd = new BD();

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string? email, string? contrasena)
    {
        Usuario? usuario = null;
        if (email != null && contrasena != null)
        {
            usuario = _bd.IniciarSesion(email, contrasena);
        }

        if (usuario == null)
        {
            ViewBag.Error = "El email o la contraseña no son correctos.";
            ViewBag.Email = email;
            return View();
        }

        GuardarUsuarioEnSesion(usuario);
        return RedirectToAction("Index", "Inicio");
    }

    public IActionResult Registrarse()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Registrarse(string? nombre, string? apellido, string? email, string? contrasena, bool aceptaTerminos)
    {
        string error;
        if (nombre == null)
        {
            error = "Falta tu nombre.";
        }
        else if (apellido == null)
        {
            error = "Falta tu apellido.";
        }
        else if (email == null || email.IndexOf("@") < 1)
        {
            error = "Revisá el email.";
        }
        else if (contrasena == null || contrasena.Length < 8)
        {
            error = "La contraseña tiene que tener al menos 8 caracteres.";
        }
        else if (!aceptaTerminos)
        {
            error = "Para seguir, aceptá los términos.";
        }
        else
        {
            bool registrado = _bd.RegistrarUsuario(nombre, apellido, email, contrasena);
            if (registrado)
            {
                Usuario? usuario = _bd.IniciarSesion(email, contrasena);
                if (usuario != null)
                {
                    GuardarUsuarioEnSesion(usuario);
                    return RedirectToAction("Index", "Inicio");
                }
            }
            error = "Ya existe una cuenta con ese email.";
        }

        ViewBag.Error = error;
        ViewBag.Nombre = nombre;
        ViewBag.Apellido = apellido;
        ViewBag.Email = email;
        ViewBag.AceptaTerminos = aceptaTerminos;
        return View();
    }

    public IActionResult CerrarSesion()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult MiCuenta(string? guardado)
    {
        string? idUsuario = HttpContext.Session.GetString("IdUsuario");
        if (idUsuario == null)
        {
            return RedirectToAction("Login");
        }

        Usuario? usuario = _bd.ObtenerUsuario(int.Parse(idUsuario));
        if (usuario == null)
        {
            return RedirectToAction("CerrarSesion");
        }

        if (guardado == "datos")
        {
            ViewBag.Mensaje = "Guardamos tus datos.";
        }
        else if (guardado == "contrasena")
        {
            ViewBag.Mensaje = "Cambiamos tu contraseña.";
        }
        return MostrarMiCuenta(usuario, usuario.Nombre, usuario.Apellido);
    }

    [HttpPost]
    public IActionResult EditarMisDatos(string? nombre, string? apellido)
    {
        string? idUsuario = HttpContext.Session.GetString("IdUsuario");
        if (idUsuario == null)
        {
            return RedirectToAction("Login");
        }

        Usuario? usuario = _bd.ObtenerUsuario(int.Parse(idUsuario));
        if (usuario == null)
        {
            return RedirectToAction("CerrarSesion");
        }

        if (nombre == null)
        {
            ViewBag.ErrorDatos = "Falta tu nombre.";
        }
        else if (apellido == null)
        {
            ViewBag.ErrorDatos = "Falta tu apellido.";
        }
        else
        {
            _bd.EditarMisDatos(usuario.IdUsuario, nombre, apellido);
            usuario.Nombre = nombre;
            usuario.Apellido = apellido;
            GuardarUsuarioEnSesion(usuario);
            return RedirectToAction("MiCuenta", new { guardado = "datos" });
        }
        return MostrarMiCuenta(usuario, nombre, apellido);
    }

    [HttpPost]
    public IActionResult CambiarContrasena(string? contrasenaActual, string? contrasenaNueva, string? repetirContrasena)
    {
        string? idUsuario = HttpContext.Session.GetString("IdUsuario");
        if (idUsuario == null)
        {
            return RedirectToAction("Login");
        }

        Usuario? usuario = _bd.ObtenerUsuario(int.Parse(idUsuario));
        if (usuario == null)
        {
            return RedirectToAction("CerrarSesion");
        }

        if (contrasenaActual == null)
        {
            ViewBag.ErrorContrasena = "Falta tu contraseña actual.";
        }
        else if (contrasenaNueva == null || contrasenaNueva.Length < 8)
        {
            ViewBag.ErrorContrasena = "La contraseña nueva tiene que tener al menos 8 caracteres.";
        }
        else if (contrasenaNueva != repetirContrasena)
        {
            ViewBag.ErrorContrasena = "Las contraseñas nuevas no coinciden.";
        }
        else if (!_bd.CambiarContrasena(usuario.IdUsuario, contrasenaActual, contrasenaNueva))
        {
            ViewBag.ErrorContrasena = "La contraseña actual no es correcta.";
        }
        else
        {
            return RedirectToAction("MiCuenta", new { guardado = "contrasena" });
        }
        return MostrarMiCuenta(usuario, usuario.Nombre, usuario.Apellido);
    }

    private IActionResult MostrarMiCuenta(Usuario usuario, string? nombre, string? apellido)
    {
        ViewBag.Nombre = HttpContext.Session.GetString("Nombre");
        ViewBag.Iniciales = HttpContext.Session.GetString("Iniciales");
        ViewBag.Email = usuario.Email;
        ViewBag.NombreUsuario = nombre;
        ViewBag.Apellido = apellido;
        return View("MiCuenta");
    }

    private void GuardarUsuarioEnSesion(Usuario usuario)
    {
        HttpContext.Session.SetString("IdUsuario", usuario.IdUsuario.ToString());
        HttpContext.Session.SetString("Nombre", usuario.Nombre);
        HttpContext.Session.SetString("Iniciales", usuario.Iniciales);
    }
}
