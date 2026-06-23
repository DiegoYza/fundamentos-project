using DarkKitchen.Datos.Contexto;
using DarkKitchen.Negocio.Servicios;

namespace DarkKitchen.Negocio.Infraestructura;

/// <summary>
/// Composition root del sistema (vive en la capa de Negocio para que la capa de
/// Presentación NUNCA instancie el ContextoBaseDatos directamente).
///
/// Crea el contexto contra la base de datos real SQL Server (instancia
/// localhost\SQLEXPRESS), configurada en <see cref="ContextoBaseDatos.OnConfiguring"/>.
/// La estructura y los datos iniciales se crean mediante migraciones de EF Core
/// (enfoque Code-First con HasData), no en tiempo de ejecución.
/// </summary>
public static class FabricaServicios
{
    /// <summary>
    /// Crea un contenedor con un contexto nuevo y los servicios listos para usar.
    /// El contenedor es desechable: usar dentro de un bloque <c>using</c> por operación
    /// o por formulario.
    /// </summary>
    public static ContenedorServicios CrearContenedor()
    {
        // Usa el constructor sin parámetros, que toma la cadena de conexión a
        // SQL Server definida en OnConfiguring del contexto.
        var contexto = new ContextoBaseDatos();
        return new ContenedorServicios(contexto);
    }
}

/// <summary>
/// Agrupa una unidad de trabajo (un contexto) junto con todos los servicios
/// construidos sobre él, ya resueltas sus dependencias entre servicios.
/// </summary>
public sealed class ContenedorServicios : IDisposable
{
    private readonly ContextoBaseDatos _contexto;

    public ContenedorServicios(ContextoBaseDatos contexto)
    {
        _contexto = contexto;

        // Servicio de acceso (auth)
        Usuarios = new ServicioUsuarios(_contexto);

        // 4 servicios especializados de negocio, con sus dependencias inyectadas:
        Inventario = new GestorInventario(_contexto);
        Pedidos = new ProcesadorPedidos(_contexto, Inventario);
        Logistica = new CoordinadorLogistico(_contexto);
        Finanzas = new AnalistaFinanciero(_contexto, Logistica);
    }

    /// <summary>Acceso directo al contexto (para consultas de lectura de las vistas).</summary>
    public ContextoBaseDatos Contexto => _contexto;

    public ServicioUsuarios Usuarios { get; }
    public GestorInventario Inventario { get; }
    public ProcesadorPedidos Pedidos { get; }
    public CoordinadorLogistico Logistica { get; }
    public AnalistaFinanciero Finanzas { get; }

    public void Dispose() => _contexto.Dispose();
}
