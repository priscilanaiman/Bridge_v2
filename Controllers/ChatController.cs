using Microsoft.AspNetCore.Mvc;
using Bridge.Models;

namespace Bridge.Controllers;

public class ChatController : Controller
{
    private BD _bd = new BD();

    public IActionResult Index(int id)
    {
        string? idUsuario = HttpContext.Session.GetString("IdUsuario");
        string? nombreUsuario = HttpContext.Session.GetString("Nombre");
        if (idUsuario == null || nombreUsuario == null)
        {
            return RedirectToAction("Login", "Sesiones");
        }

        Grupo? grupo = _bd.ObtenerGrupo(id, int.Parse(idUsuario));
        if (grupo == null)
        {
            return RedirectToAction("Index", "Inicio");
        }

        HttpContext.Session.SetString("IdGrupo", grupo.IdGrupo.ToString());
        ViewBag.Nombre = nombreUsuario;
        ViewBag.Iniciales = HttpContext.Session.GetString("Iniciales");
        ViewBag.Grupo = grupo;
        ViewBag.SeccionChat = "page";

        List<Mensaje> mensajes = _bd.ObtenerMensajesDelGrupo(grupo.IdGrupo);
        PrepararMensajesParaMostrar(mensajes, int.Parse(idUsuario));
        ViewBag.Mensajes = mensajes;
        if (mensajes.Count == 0)
        {
            ViewBag.SinMensajes = "Todavía no hay mensajes. Escribí el primero.";
        }
        return View();
    }

    [HttpPost]
    public IActionResult Enviar(int id, string? texto)
    {
        string? idUsuario = HttpContext.Session.GetString("IdUsuario");
        if (idUsuario == null)
        {
            return RedirectToAction("Login", "Sesiones");
        }

        if (texto != null && texto.Trim() != "" && texto.Length <= 1000)
        {
            _bd.EnviarMensaje(id, int.Parse(idUsuario), texto.Trim());
        }
        return RedirectToAction("Index", new { id = id });
    }

    private void PrepararMensajesParaMostrar(List<Mensaje> mensajes, int idUsuario)
    {
        foreach (Mensaje mensaje in mensajes)
        {
            if (mensaje.IdUsuario == null)
            {
                mensaje.Clase = "sistema";
            }
            else if (mensaje.IdUsuario == idUsuario)
            {
                mensaje.Clase = "mine";
                mensaje.Autor = "Vos";
            }
            else if (mensaje.Rol == null)
            {
                mensaje.Autor = mensaje.NombreCompleto + " · Ya no está en el grupo";
            }
            else
            {
                mensaje.Autor = mensaje.NombreCompleto + " · " + mensaje.Rol;
            }
        }
    }
}
