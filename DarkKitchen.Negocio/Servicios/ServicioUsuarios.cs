using DarkKitchen.Datos.Contexto;
using DarkKitchen.Datos.Entidades;

namespace DarkKitchen.Negocio.Servicios;

/// <summary>
/// SERVICIO DE ACCESO (autenticación). Es un servicio auxiliar, separado de los
/// 4 servicios especializados de negocio (que cubren inventario, pedidos, finanzas
/// y logística). Maneja el login y registro de usuarios.
///
/// IMPORTANTE: la comparación de contraseñas es en TEXTO PLANO (sin hash ni
/// encriptación) por requisito educativo del proyecto.
/// </summary>
public class ServicioUsuarios
{
    private readonly ContextoBaseDatos _contexto;

    public ServicioUsuarios(ContextoBaseDatos contexto)
    {
        _contexto = contexto;
    }

    /// <summary>Indica si ya existe al menos un usuario registrado en el sistema.</summary>
    public bool ExisteAlgunUsuario()
    {
        return _contexto.Usuarios.Any();
    }

    /// <summary>
    /// Valida las credenciales comparando texto plano contra la tabla Usuarios.
    /// Devuelve el usuario si coincide; de lo contrario, null.
    /// </summary>
    public Usuario? ValidarLogin(string nombreUsuario, string contrasenaPlana)
    {
        return _contexto.Usuarios.FirstOrDefault(u =>
            u.NombreUsuario == nombreUsuario &&
            u.ContrasenaPlana == contrasenaPlana);
    }

    /// <summary>
    /// Registra un nuevo usuario. Lanza excepción si el nombre de usuario ya existe.
    /// </summary>
    public Usuario Registrar(string nombreUsuario, string contrasenaPlana, string rol)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario))
            throw new ArgumentException("El nombre de usuario es obligatorio.", nameof(nombreUsuario));
        if (string.IsNullOrWhiteSpace(contrasenaPlana))
            throw new ArgumentException("La contraseña es obligatoria.", nameof(contrasenaPlana));

        bool yaExiste = _contexto.Usuarios.Any(u => u.NombreUsuario == nombreUsuario);
        if (yaExiste)
            throw new InvalidOperationException($"El usuario '{nombreUsuario}' ya existe.");

        var usuario = new Usuario
        {
            NombreUsuario = nombreUsuario,
            ContrasenaPlana = contrasenaPlana,
            Rol = string.IsNullOrWhiteSpace(rol) ? "Empleado" : rol
        };

        _contexto.Usuarios.Add(usuario);
        _contexto.SaveChanges();
        return usuario;
    }
}
