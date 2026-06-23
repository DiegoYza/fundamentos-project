namespace DarkKitchen.Datos.Entidades;

/// <summary>
/// Usuario del sistema. Login y registro simples.
/// IMPORTANTE: la contraseña se guarda en TEXTO PLANO (sin hash) por requisito educativo.
/// </summary>
public class Usuario
{
    /// <summary>Llave primaria autoincremental.</summary>
    public int Id { get; set; }

    /// <summary>Nombre de usuario único para iniciar sesión.</summary>
    public string NombreUsuario { get; set; } = string.Empty;

    /// <summary>Contraseña en texto plano (comparación directa, sin encriptar).</summary>
    public string ContrasenaPlana { get; set; } = string.Empty;

    /// <summary>Rol del usuario. Ej: "Administrador", "Empleado".</summary>
    public string Rol { get; set; } = string.Empty;
}
