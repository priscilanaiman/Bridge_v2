namespace Bridge.Models;

public class Mensaje
{
    public int IdMensaje { get; set; }
    public int? IdUsuario { get; set; }
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Rol { get; set; }
    public string Texto { get; set; } = "";
    public DateTime FechaHora { get; set; }

    public string Clase { get; set; } = "";
    public string Autor { get; set; } = "";

    public string Iniciales
    {
        get
        {
            if (Nombre == null || Apellido == null)
            {
                return "";
            }
            return (Nombre.Substring(0, 1) + Apellido.Substring(0, 1)).ToUpper();
        }
    }

    public string FechaHoraTexto
    {
        get
        {
            return FechaHora.ToString("dd/MM HH:mm");
        }
    }

    public string NombreCompleto
    {
        get
        {
            return Nombre + " " + Apellido;
        }
    }
}
