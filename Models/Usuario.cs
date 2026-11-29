namespace Bridge.Models;

public class Usuario
{
    public int IdUsuario { get; set; }
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public string Email { get; set; } = "";

    public string Iniciales
    {
        get
        {
            return (Nombre.Substring(0, 1) + Apellido.Substring(0, 1)).ToUpper();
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
