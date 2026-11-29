using Microsoft.AspNetCore.Mvc;
using Bridge.Models;

namespace Bridge.Controllers;

public class GruposController : Controller
{
    private BD _bd = new BD();

    public IActionResult Crear()
    {
        string? nombreUsuario = HttpContext.Session.GetString("Nombre");
        if (nombreUsuario == null)
        {
            return RedirectToAction("Login", "Sesiones");
        }

        CargarUsuarioEnLaVista(nombreUsuario);
        return View();
    }

    [HttpPost]
    public IActionResult Crear(string? nombre, string? apellido, DateTime? fechaNacimiento, string? rol, string? condicionSalud)
    {
        string? idUsuario = HttpContext.Session.GetString("IdUsuario");
        string? nombreUsuario = HttpContext.Session.GetString("Nombre");
        if (idUsuario == null || nombreUsuario == null)
        {
            return RedirectToAction("Login", "Sesiones");
        }

        string? error = ValidarDatosDelAdultoMayor(nombre, apellido, fechaNacimiento);
        if (error == null && rol == null)
        {
            error = "Elegí qué sos de la persona.";
        }
        if (error == null && nombre != null && apellido != null && fechaNacimiento != null && rol != null)
        {
            int idGrupo = _bd.CrearGrupo(int.Parse(idUsuario), nombre, apellido, fechaNacimiento.Value, condicionSalud, rol);
            AvisarGrupoCreado(idGrupo, int.Parse(idUsuario), nombre);
            return RedirectToAction("Ver", new { id = idGrupo });
        }

        CargarUsuarioEnLaVista(nombreUsuario);
        ViewBag.Error = error;
        CargarDatosDelAdultoMayorEnLaVista(nombre, apellido, fechaNacimiento, condicionSalud);
        return View();
    }

    public IActionResult Editar(int id)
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
        if (grupo.IdUsuarioResponsable != int.Parse(idUsuario))
        {
            return RedirectToAction("Ver", new { id = grupo.IdGrupo });
        }

        CargarUsuarioEnLaVista(nombreUsuario);
        ViewBag.Grupo = grupo;
        CargarDatosDelAdultoMayorEnLaVista(grupo.Nombre, grupo.Apellido, grupo.FechaNacimiento, grupo.CondicionSalud);
        return View();
    }

    [HttpPost]
    public IActionResult Editar(int id, string? nombre, string? apellido, DateTime? fechaNacimiento, string? condicionSalud)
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
        if (grupo.IdUsuarioResponsable != int.Parse(idUsuario))
        {
            return RedirectToAction("Ver", new { id = grupo.IdGrupo });
        }

        string? error = ValidarDatosDelAdultoMayor(nombre, apellido, fechaNacimiento);
        if (error == null && nombre != null && apellido != null && fechaNacimiento != null)
        {
            if (_bd.EditarGrupo(grupo.IdGrupo, int.Parse(idUsuario), nombre, apellido, fechaNacimiento.Value, condicionSalud))
            {
                AvisarDatosEditados(grupo.IdGrupo, int.Parse(idUsuario), nombre);
            }
            return RedirectToAction("Ver", new { id = grupo.IdGrupo });
        }

        CargarUsuarioEnLaVista(nombreUsuario);
        ViewBag.Grupo = grupo;
        ViewBag.Error = error;
        CargarDatosDelAdultoMayorEnLaVista(nombre, apellido, fechaNacimiento, condicionSalud);
        return View();
    }

    public IActionResult Eliminar(int id)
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
        if (grupo.IdUsuarioResponsable != int.Parse(idUsuario))
        {
            return RedirectToAction("Ver", new { id = grupo.IdGrupo });
        }

        List<Miembro> otrosMiembros = _bd.ObtenerOtrosMiembrosDelGrupo(grupo.IdGrupo, int.Parse(idUsuario));
        CargarUsuarioEnLaVista(nombreUsuario);
        ViewBag.Grupo = grupo;
        if (otrosMiembros.Count == 0)
        {
            ViewBag.AvisoMiembros = "Sos la única persona del grupo.";
        }
        else if (otrosMiembros.Count == 1)
        {
            ViewBag.AvisoMiembros = "La otra persona del grupo va a dejar de verlo.";
        }
        else
        {
            ViewBag.AvisoMiembros = "Las otras " + otrosMiembros.Count + " personas del grupo van a dejar de verlo.";
        }
        return View();
    }

    [HttpPost]
    public IActionResult ConfirmarEliminacion(int id)
    {
        string? idUsuario = HttpContext.Session.GetString("IdUsuario");
        if (idUsuario == null)
        {
            return RedirectToAction("Login", "Sesiones");
        }

        if (_bd.EliminarGrupo(id, int.Parse(idUsuario)))
        {
            HttpContext.Session.Remove("IdGrupo");
            return RedirectToAction("Index", "Inicio");
        }
        return RedirectToAction("Ver", new { id = id });
    }

    private string? ValidarDatosDelAdultoMayor(string? nombre, string? apellido, DateTime? fechaNacimiento)
    {
        if (nombre == null)
        {
            return "Falta el nombre.";
        }
        if (apellido == null)
        {
            return "Falta el apellido.";
        }
        if (fechaNacimiento == null)
        {
            return "Falta la fecha de nacimiento.";
        }
        if (fechaNacimiento.Value >= DateTime.Today)
        {
            return "La fecha de nacimiento tiene que ser anterior a hoy.";
        }
        return null;
    }

    private void CargarDatosDelAdultoMayorEnLaVista(string? nombre, string? apellido, DateTime? fechaNacimiento, string? condicionSalud)
    {
        ViewBag.NombreAdultoMayor = nombre;
        ViewBag.Apellido = apellido;
        ViewBag.CondicionSalud = condicionSalud;
        if (fechaNacimiento != null)
        {
            ViewBag.FechaNacimiento = fechaNacimiento.Value.ToString("yyyy-MM-dd");
        }
    }

    public IActionResult Ver(int id)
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
        CargarUsuarioEnLaVista(nombreUsuario);
        ViewBag.Grupo = grupo;
        ViewBag.Responsable = _bd.ObtenerResponsableDelGrupo(grupo.IdGrupo);
        CargarMiembrosEnLaVista(grupo, int.Parse(idUsuario));
        ViewBag.SeccionInicio = "page";
        if (grupo.IdUsuarioResponsable == int.Parse(idUsuario))
        {
            ViewBag.TextoEditarDatos = "Editar datos";
        }
        if (grupo.CondicionSalud == null)
        {
            ViewBag.CondicionSalud = "Sin condición de salud cargada";
        }
        else
        {
            ViewBag.CondicionSalud = grupo.CondicionSalud;
        }
        return View();
    }

    public IActionResult Miembros(int id)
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

        return MostrarMiembros(grupo, int.Parse(idUsuario), nombreUsuario);
    }

    [HttpPost]
    public IActionResult AgregarMiembro(int id, string? email, string? rol)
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
        if (grupo.IdUsuarioResponsable != int.Parse(idUsuario))
        {
            return RedirectToAction("Miembros", new { id = grupo.IdGrupo });
        }

        string error;
        if (email == null)
        {
            error = "Falta el email.";
        }
        else if (rol == null)
        {
            error = "Elegí qué es de " + grupo.Nombre + ".";
        }
        else
        {
            Usuario? usuario = _bd.ObtenerUsuarioPorEmail(email);
            if (usuario == null)
            {
                error = "No hay ninguna cuenta con ese email. Pedile que se registre en Bridge y volvé a intentar.";
            }
            else if (!_bd.AgregarMiembroAlGrupo(grupo.IdGrupo, usuario.IdUsuario, rol))
            {
                error = usuario.Nombre + " ya está en el grupo.";
            }
            else
            {
                AvisarMiembroAgregado(grupo.IdGrupo, int.Parse(idUsuario), usuario, rol);
                return RedirectToAction("Miembros", new { id = grupo.IdGrupo });
            }
        }

        ViewBag.Error = error;
        ViewBag.Email = email;
        return MostrarMiembros(grupo, int.Parse(idUsuario), nombreUsuario);
    }

    [HttpPost]
    public IActionResult CambiarRol(int id, int idUsuarioMiembro, string? rol)
    {
        string? idUsuario = HttpContext.Session.GetString("IdUsuario");
        if (idUsuario == null)
        {
            return RedirectToAction("Login", "Sesiones");
        }

        Grupo? grupo = _bd.ObtenerGrupo(id, int.Parse(idUsuario));
        if (grupo == null)
        {
            return RedirectToAction("Index", "Inicio");
        }

        bool esResponsable = grupo.IdUsuarioResponsable == int.Parse(idUsuario);
        bool esSuPropioRol = idUsuarioMiembro == int.Parse(idUsuario);
        if (rol != null && (esResponsable || esSuPropioRol))
        {
            Miembro? miembro = _bd.ObtenerMiembro(grupo.IdGrupo, idUsuarioMiembro);
            bool cambiaDeRol = miembro != null && miembro.Rol != rol;
            if (cambiaDeRol && miembro != null && _bd.CambiarRolDelMiembro(grupo.IdGrupo, idUsuarioMiembro, rol))
            {
                AvisarCambioDeRol(grupo.IdGrupo, int.Parse(idUsuario), miembro, rol);
            }
        }
        return RedirectToAction("Miembros", new { id = grupo.IdGrupo });
    }

    [HttpPost]
    public IActionResult QuitarMiembro(int id, int idUsuarioMiembro)
    {
        string? idUsuario = HttpContext.Session.GetString("IdUsuario");
        if (idUsuario == null)
        {
            return RedirectToAction("Login", "Sesiones");
        }

        Grupo? grupo = _bd.ObtenerGrupo(id, int.Parse(idUsuario));
        if (grupo == null)
        {
            return RedirectToAction("Index", "Inicio");
        }

        if (grupo.IdUsuarioResponsable == int.Parse(idUsuario))
        {
            Miembro? quitado = _bd.ObtenerMiembro(grupo.IdGrupo, idUsuarioMiembro);
            if (quitado != null && _bd.QuitarMiembroDelGrupo(grupo.IdGrupo, idUsuarioMiembro))
            {
                AvisarMiembroQuitado(grupo.IdGrupo, int.Parse(idUsuario), quitado);
            }
        }
        return RedirectToAction("Miembros", new { id = grupo.IdGrupo });
    }

    public IActionResult TransferirResponsable(int id, int idUsuarioMiembro)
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

        Miembro? nuevoResponsable = _bd.ObtenerMiembro(grupo.IdGrupo, idUsuarioMiembro);
        bool esResponsable = grupo.IdUsuarioResponsable == int.Parse(idUsuario);
        if (!esResponsable || nuevoResponsable == null || idUsuarioMiembro == int.Parse(idUsuario))
        {
            return RedirectToAction("Miembros", new { id = grupo.IdGrupo });
        }

        CargarUsuarioEnLaVista(nombreUsuario);
        ViewBag.Grupo = grupo;
        ViewBag.NuevoResponsable = nuevoResponsable;
        return View();
    }

    [HttpPost]
    public IActionResult ConfirmarTransferencia(int id, int idUsuarioMiembro)
    {
        string? idUsuario = HttpContext.Session.GetString("IdUsuario");
        if (idUsuario == null)
        {
            return RedirectToAction("Login", "Sesiones");
        }

        Miembro? nuevoResponsable = _bd.ObtenerMiembro(id, idUsuarioMiembro);
        if (nuevoResponsable != null && _bd.TransferirResponsable(id, int.Parse(idUsuario), idUsuarioMiembro))
        {
            AvisarTransferenciaDeResponsable(id, int.Parse(idUsuario), nuevoResponsable);
        }
        return RedirectToAction("Miembros", new { id = id });
    }

    [HttpPost]
    public IActionResult Salir(int id)
    {
        string? idUsuario = HttpContext.Session.GetString("IdUsuario");
        if (idUsuario == null)
        {
            return RedirectToAction("Login", "Sesiones");
        }

        if (_bd.QuitarMiembroDelGrupo(id, int.Parse(idUsuario)))
        {
            AvisarSalidaDelGrupo(id, int.Parse(idUsuario));
            HttpContext.Session.Remove("IdGrupo");
            return RedirectToAction("Index", "Inicio");
        }
        return RedirectToAction("Miembros", new { id = id });
    }

    private IActionResult MostrarMiembros(Grupo grupo, int idUsuario, string nombreUsuario)
    {
        CargarUsuarioEnLaVista(nombreUsuario);
        ViewBag.Grupo = grupo;
        ViewBag.Responsable = _bd.ObtenerResponsableDelGrupo(grupo.IdGrupo);
        ViewBag.Roles = ObtenerRoles();
        CargarMiembrosEnLaVista(grupo, idUsuario);

        if (grupo.IdUsuarioResponsable == idUsuario)
        {
            return View("AdministrarMiembros");
        }
        return View("Miembros");
    }

    private void CargarMiembrosEnLaVista(Grupo grupo, int idUsuario)
    {
        List<Miembro> yo = new List<Miembro>();
        if (grupo.IdUsuarioResponsable == idUsuario)
        {
            ViewBag.MarcaResponsable = "Vos";
        }
        else
        {
            Miembro? miembro = _bd.ObtenerMiembro(grupo.IdGrupo, idUsuario);
            if (miembro != null)
            {
                yo.Add(miembro);
            }
        }

        List<Miembro> otros = _bd.ObtenerOtrosMiembrosDelGrupo(grupo.IdGrupo, idUsuario);
        ViewBag.Yo = yo;
        ViewBag.Miembros = otros;
        if (yo.Count + otros.Count == 0)
        {
            ViewBag.SinMiembros = "Todavía no hay nadie más en el grupo.";
        }
    }

    private List<string> ObtenerRoles()
    {
        List<string> roles = new List<string>();
        roles.Add("Hijo/a");
        roles.Add("Nieto/a");
        roles.Add("Sobrino/a");
        roles.Add("Hermano/a");
        roles.Add("Esposo/a");
        roles.Add("Yerno/Nuera");
        roles.Add("Cuidador/a");
        roles.Add("Otros");
        return roles;
    }

    private void AvisarGrupoCreado(int idGrupo, int idUsuario, string nombreAdultoMayor)
    {
        _bd.EnviarMensajeDeSistema(idGrupo, ObtenerNombreCompleto(idUsuario) + " creó el grupo de cuidado de " + nombreAdultoMayor);
    }

    private void AvisarDatosEditados(int idGrupo, int idUsuario, string nombreAdultoMayor)
    {
        _bd.EnviarMensajeDeSistema(idGrupo, ObtenerNombreCompleto(idUsuario) + " actualizó los datos de " + nombreAdultoMayor);
    }

    private void AvisarMiembroAgregado(int idGrupo, int idUsuario, Usuario agregado, string rol)
    {
        _bd.EnviarMensajeDeSistema(idGrupo, ObtenerNombreCompleto(idUsuario) + " agregó a " + agregado.NombreCompleto + " como " + rol);
    }

    private void AvisarMiembroQuitado(int idGrupo, int idUsuario, Miembro quitado)
    {
        _bd.EnviarMensajeDeSistema(idGrupo, ObtenerNombreCompleto(idUsuario) + " quitó a " + quitado.NombreCompleto + " del grupo");
    }

    private void AvisarSalidaDelGrupo(int idGrupo, int idUsuario)
    {
        _bd.EnviarMensajeDeSistema(idGrupo, ObtenerNombreCompleto(idUsuario) + " salió del grupo");
    }

    private void AvisarCambioDeRol(int idGrupo, int idUsuario, Miembro miembro, string rol)
    {
        if (miembro.IdUsuario == idUsuario)
        {
            _bd.EnviarMensajeDeSistema(idGrupo, miembro.NombreCompleto + " ahora es " + rol);
        }
        else
        {
            _bd.EnviarMensajeDeSistema(idGrupo, ObtenerNombreCompleto(idUsuario) + " cambió el rol de " + miembro.NombreCompleto + " a " + rol);
        }
    }

    private void AvisarTransferenciaDeResponsable(int idGrupo, int idUsuario, Miembro nuevoResponsable)
    {
        _bd.EnviarMensajeDeSistema(idGrupo, ObtenerNombreCompleto(idUsuario) + " le pasó el rol de responsable a " + nuevoResponsable.NombreCompleto);
    }

    private string ObtenerNombreCompleto(int idUsuario)
    {
        Usuario? usuario = _bd.ObtenerUsuario(idUsuario);
        if (usuario == null)
        {
            return "";
        }
        return usuario.NombreCompleto;
    }

    private void CargarUsuarioEnLaVista(string nombreUsuario)
    {
        ViewBag.Nombre = nombreUsuario;
        ViewBag.Iniciales = HttpContext.Session.GetString("Iniciales");
    }
}
