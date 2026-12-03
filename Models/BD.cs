using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;

namespace Bridge.Models;

public class BD
{  // CAMBIAR A localhost
    private string _connectionString = @"Server=.\SQLEXPRESS;DataBase=Bridge;Integrated Security=True;TrustServerCertificate=True;";

    public bool RegistrarUsuario(string nombre, string apellido, string email, string contrasena)
    {
        int registrosAfectados = 0;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "RegistrarUsuario";
            registrosAfectados = connection.Execute(
                storedProcedure,
                new { Nombre = nombre, Apellido = apellido, Email = email, Contrasena = contrasena, FechaRegistro = DateTime.Now },
                commandType: CommandType.StoredProcedure
            );
        }
        return registrosAfectados > 0;
    }

    public Usuario? IniciarSesion(string email, string contrasena)
    {
        Usuario? usuario = null;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "IniciarSesion";
            usuario = connection.QueryFirstOrDefault<Usuario>(
                storedProcedure,
                new { Email = email, Contrasena = contrasena },
                commandType: CommandType.StoredProcedure
            );
        }
        return usuario;
    }

    public int CrearGrupo(int idUsuario, string nombre, string apellido, DateTime fechaNacimiento, string? condicionSalud, string rol)
    {
        int idGrupo = 0;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "CrearGrupo";
            idGrupo = connection.QueryFirstOrDefault<int>(
                storedProcedure,
                new { IdUsuario = idUsuario, Nombre = nombre, Apellido = apellido, FechaNacimiento = fechaNacimiento, CondicionSalud = condicionSalud, Rol = rol },
                commandType: CommandType.StoredProcedure
            );
        }
        return idGrupo;
    }

    public List<Grupo> ObtenerMisGrupos(int idUsuario)
    {
        List<Grupo> grupos = new List<Grupo>();
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "ObtenerMisGrupos";
            grupos = connection.Query<Grupo>(
                storedProcedure,
                new { IdUsuario = idUsuario },
                commandType: CommandType.StoredProcedure
            ).ToList();
        }
        return grupos;
    }

    public Grupo? ObtenerGrupo(int idGrupo, int idUsuario)
    {
        Grupo? grupo = null;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "ObtenerGrupo";
            grupo = connection.QueryFirstOrDefault<Grupo>(
                storedProcedure,
                new { IdGrupo = idGrupo, IdUsuario = idUsuario },
                commandType: CommandType.StoredProcedure
            );
        }
        return grupo;
    }

    public bool EditarGrupo(int idGrupo, int idUsuario, string nombre, string apellido, DateTime fechaNacimiento, string? condicionSalud)
    {
        int registrosAfectados = 0;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "EditarGrupo";
            registrosAfectados = connection.Execute(
                storedProcedure,
                new { IdGrupo = idGrupo, IdUsuario = idUsuario, Nombre = nombre, Apellido = apellido, FechaNacimiento = fechaNacimiento, CondicionSalud = condicionSalud },
                commandType: CommandType.StoredProcedure
            );
        }
        return registrosAfectados > 0;
    }

    public Miembro? ObtenerResponsableDelGrupo(int idGrupo)
    {
        Miembro? responsable = null;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "ObtenerResponsableDelGrupo";
            responsable = connection.QueryFirstOrDefault<Miembro>(
                storedProcedure,
                new { IdGrupo = idGrupo },
                commandType: CommandType.StoredProcedure
            );
        }
        return responsable;
    }

    public Miembro? ObtenerMiembro(int idGrupo, int idUsuario)
    {
        Miembro? miembro = null;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "ObtenerMiembro";
            miembro = connection.QueryFirstOrDefault<Miembro>(
                storedProcedure,
                new { IdGrupo = idGrupo, IdUsuario = idUsuario },
                commandType: CommandType.StoredProcedure
            );
        }
        return miembro;
    }

    public List<Miembro> ObtenerOtrosMiembrosDelGrupo(int idGrupo, int idUsuario)
    {
        List<Miembro> miembros = new List<Miembro>();
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "ObtenerOtrosMiembrosDelGrupo";
            miembros = connection.Query<Miembro>(
                storedProcedure,
                new { IdGrupo = idGrupo, IdUsuario = idUsuario },
                commandType: CommandType.StoredProcedure
            ).ToList();
        }
        return miembros;
    }

    public Usuario? ObtenerUsuarioPorEmail(string email)
    {
        Usuario? usuario = null;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "ObtenerUsuarioPorEmail";
            usuario = connection.QueryFirstOrDefault<Usuario>(
                storedProcedure,
                new { Email = email },
                commandType: CommandType.StoredProcedure
            );
        }
        return usuario;
    }

    public bool AgregarMiembroAlGrupo(int idGrupo, int idUsuario, string rol)
    {
        int registrosAfectados = 0;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "AgregarMiembroAlGrupo";
            registrosAfectados = connection.Execute(
                storedProcedure,
                new { IdGrupo = idGrupo, IdUsuario = idUsuario, Rol = rol },
                commandType: CommandType.StoredProcedure
            );
        }
        return registrosAfectados > 0;
    }

    public bool CambiarRolDelMiembro(int idGrupo, int idUsuario, string rol)
    {
        int registrosAfectados = 0;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "CambiarRolDelMiembro";
            registrosAfectados = connection.Execute(
                storedProcedure,
                new { IdGrupo = idGrupo, IdUsuario = idUsuario, Rol = rol },
                commandType: CommandType.StoredProcedure
            );
        }
        return registrosAfectados > 0;
    }

    public bool QuitarMiembroDelGrupo(int idGrupo, int idUsuario)
    {
        int registrosAfectados = 0;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "QuitarMiembroDelGrupo";
            registrosAfectados = connection.Execute(
                storedProcedure,
                new { IdGrupo = idGrupo, IdUsuario = idUsuario },
                commandType: CommandType.StoredProcedure
            );
        }
        return registrosAfectados > 0;
    }

    public bool TransferirResponsable(int idGrupo, int idUsuario, int idUsuarioNuevoResponsable)
    {
        int registrosAfectados = 0;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "TransferirResponsable";
            registrosAfectados = connection.Execute(
                storedProcedure,
                new { IdGrupo = idGrupo, IdUsuario = idUsuario, IdUsuarioNuevoResponsable = idUsuarioNuevoResponsable },
                commandType: CommandType.StoredProcedure
            );
        }
        return registrosAfectados > 0;
    }

    public bool EliminarGrupo(int idGrupo, int idUsuario)
    {
        int registrosAfectados = 0;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "EliminarGrupo";
            registrosAfectados = connection.Execute(
                storedProcedure,
                new { IdGrupo = idGrupo, IdUsuario = idUsuario },
                commandType: CommandType.StoredProcedure
            );
        }
        return registrosAfectados > 0;
    }

    public Usuario? ObtenerUsuario(int idUsuario)
    {
        Usuario? usuario = null;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "ObtenerUsuario";
            usuario = connection.QueryFirstOrDefault<Usuario>(
                storedProcedure,
                new { IdUsuario = idUsuario },
                commandType: CommandType.StoredProcedure
            );
        }
        return usuario;
    }

    public bool EditarMisDatos(int idUsuario, string nombre, string apellido)
    {
        int registrosAfectados = 0;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "EditarMisDatos";
            registrosAfectados = connection.Execute(
                storedProcedure,
                new { IdUsuario = idUsuario, Nombre = nombre, Apellido = apellido },
                commandType: CommandType.StoredProcedure
            );
        }
        return registrosAfectados > 0;
    }

    public bool CambiarContrasena(int idUsuario, string contrasenaActual, string contrasenaNueva)
    {
        int registrosAfectados = 0;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "CambiarContrasena";
            registrosAfectados = connection.Execute(
                storedProcedure,
                new { IdUsuario = idUsuario, ContrasenaActual = contrasenaActual, ContrasenaNueva = contrasenaNueva },
                commandType: CommandType.StoredProcedure
            );
        }
        return registrosAfectados > 0;
    }

    public List<Mensaje> ObtenerMensajesDelGrupo(int idGrupo)
    {
        List<Mensaje> mensajes = new List<Mensaje>();
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "ObtenerMensajesDelGrupo";
            mensajes = connection.Query<Mensaje>(
                storedProcedure,
                new { IdGrupo = idGrupo },
                commandType: CommandType.StoredProcedure
            ).ToList();
        }
        return mensajes;
    }

    public bool EnviarMensaje(int idGrupo, int idUsuario, string texto)
    {
        int registrosAfectados = 0;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "EnviarMensaje";
            registrosAfectados = connection.Execute(
                storedProcedure,
                new { IdGrupo = idGrupo, IdUsuario = idUsuario, Texto = texto, FechaHora = DateTime.Now },
                commandType: CommandType.StoredProcedure
            );
        }
        return registrosAfectados > 0;
    }

    public bool EnviarMensajeDeSistema(int idGrupo, string texto)
    {
        int registrosAfectados = 0;
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string storedProcedure = "EnviarMensajeDeSistema";
            registrosAfectados = connection.Execute(
                storedProcedure,
                new { IdGrupo = idGrupo, Texto = texto, FechaHora = DateTime.Now },
                commandType: CommandType.StoredProcedure
            );
        }
        return registrosAfectados > 0;
    }
       public List<Rol> ObtenerRoles()
    {
        List<Rol> roles = new List<Rol>();

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {

            string storedProcedure = "ObtenerRoles";
            roles = connection.Query<Rol>(
                storedProcedure,
                commandType: CommandType.StoredProcedure
            ).ToList();
        }
        return roles;
    }

}
