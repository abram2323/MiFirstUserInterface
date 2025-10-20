using System.Collections.Generic;

public class Usuario
{
    public string Nombre { get; set; }
    public string UsuarioLogin { get; set; }
    public string Email { get; set; }
    public string Contrasena { get; set; }
}

public static class DatosUsuarios
{
    public static List<Usuario> ListaUsuarios { get; } = new List<Usuario>();
}
