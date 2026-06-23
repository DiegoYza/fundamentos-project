using DarkKitchen.Datos.Entidades;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.Datos.Contexto;

/// <summary>
/// Contexto de Entity Framework Core (enfoque Code-First) para SQL Server.
/// Expone las 9 tablas del sistema. NO contiene datos de prueba (semilla vacía).
/// La base de datos real todavía NO ha sido creada.
/// </summary>
public class ContextoBaseDatos : DbContext
{
    /// <summary>
    /// Constructor sin parámetros. Permite que las herramientas de diseño de EF Core
    /// y la capa de Negocio creen el contexto usando la configuración de OnConfiguring.
    /// </summary>
    public ContextoBaseDatos()
    {
    }

    /// <summary>
    /// Constructor que recibe opciones externas (por ejemplo, desde la capa de Negocio).
    /// </summary>
    public ContextoBaseDatos(DbContextOptions<ContextoBaseDatos> opciones)
        : base(opciones)
    {
    }

    // ----- Tablas (DbSet) -----

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Producto> Productos { get; set; }
    public DbSet<Ingrediente> Ingredientes { get; set; }
    public DbSet<Receta> Recetas { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<DetallePedido> DetallesPedido { get; set; }
    public DbSet<Merma> Mermas { get; set; }
    public DbSet<GastoOperativo> GastosOperativos { get; set; }
    public DbSet<ComboDetalle> ComboDetalles { get; set; }

    /// <summary>
    /// Configuración de la conexión a SQL Server.
    /// NOTA: cadena de conexión de marcador (placeholder). La BD real aún no existe.
    /// </summary>
    protected override void OnConfiguring(DbContextOptionsBuilder opciones)
    {
        if (!opciones.IsConfigured)
        {
            opciones.UseSqlServer(
                "Server=localhost\\SQLEXPRESS;Database=DarkKitchenDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    /// <summary>
    /// Configuración del modelo mediante Fluent API: precisión monetaria,
    /// índice único, valores por defecto y comportamiento de borrado restringido.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelo)
    {
        // --- Usuarios: nombre de usuario único ---
        modelo.Entity<Usuario>()
            .HasIndex(u => u.NombreUsuario)
            .IsUnique();

        // --- Precisión monetaria decimal(18,2) ---
        modelo.Entity<Producto>().Property(p => p.Precio).HasPrecision(18, 2);
        modelo.Entity<Ingrediente>().Property(i => i.StockActual).HasPrecision(18, 2);
        modelo.Entity<Ingrediente>().Property(i => i.CostoPorUnidad).HasPrecision(18, 2);
        modelo.Entity<Receta>().Property(r => r.CantidadRequerida).HasPrecision(18, 2);
        modelo.Entity<Pedido>().Property(p => p.MontoTotal).HasPrecision(18, 2);
        modelo.Entity<Pedido>().Property(p => p.CostoDeliveryCobrado).HasPrecision(18, 2);
        modelo.Entity<Pedido>().Property(p => p.PagoMotorizado).HasPrecision(18, 2);
        modelo.Entity<DetallePedido>().Property(d => d.PrecioUnitario).HasPrecision(18, 2);
        modelo.Entity<Merma>().Property(m => m.Cantidad).HasPrecision(18, 2);
        modelo.Entity<GastoOperativo>().Property(g => g.Monto).HasPrecision(18, 2);

        // --- Producto activo por defecto ---
        modelo.Entity<Producto>().Property(p => p.EstaActivo).HasDefaultValue(true);

        // --- Relaciones y borrado restringido (proteger histórico de ventas) ---

        // Receta -> Producto / Ingrediente
        modelo.Entity<Receta>()
            .HasOne(r => r.Producto)
            .WithMany(p => p.Recetas)
            .HasForeignKey(r => r.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelo.Entity<Receta>()
            .HasOne(r => r.Ingrediente)
            .WithMany(i => i.Recetas)
            .HasForeignKey(r => r.IngredienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Pedido -> Cliente
        modelo.Entity<Pedido>()
            .HasOne(p => p.Cliente)
            .WithMany(c => c.Pedidos)
            .HasForeignKey(p => p.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // DetallePedido -> Pedido / Producto
        modelo.Entity<DetallePedido>()
            .HasOne(d => d.Pedido)
            .WithMany(p => p.Detalles)
            .HasForeignKey(d => d.PedidoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelo.Entity<DetallePedido>()
            .HasOne(d => d.Producto)
            .WithMany(p => p.DetallesPedido)
            .HasForeignKey(d => d.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Merma -> Ingrediente
        modelo.Entity<Merma>()
            .HasOne(m => m.Ingrediente)
            .WithMany(i => i.Mermas)
            .HasForeignKey(m => m.IngredienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // ComboDetalle -> Producto (dos FKs al mismo Producto: combo y componente).
        // Sin navegación inversa para no recargar Producto; Restrict para evitar
        // múltiples rutas de borrado en cascada.
        modelo.Entity<ComboDetalle>()
            .HasOne(cd => cd.Combo)
            .WithMany()
            .HasForeignKey(cd => cd.ComboId)
            .OnDelete(DeleteBehavior.Restrict);

        modelo.Entity<ComboDetalle>()
            .HasOne(cd => cd.ProductoComponente)
            .WithMany()
            .HasForeignKey(cd => cd.ProductoComponenteId)
            .OnDelete(DeleteBehavior.Restrict);

        // ----- Datos iniciales del negocio (semilla con HasData) -----
        modelo.Entity<Usuario>().HasData(SembradoInicial.Usuarios());
        modelo.Entity<Ingrediente>().HasData(SembradoInicial.Ingredientes());
        modelo.Entity<Producto>().HasData(SembradoInicial.Productos());
        modelo.Entity<Receta>().HasData(SembradoInicial.Recetas());
        modelo.Entity<ComboDetalle>().HasData(SembradoInicial.Combos());
        modelo.Entity<Cliente>().HasData(SembradoInicial.Clientes());
        modelo.Entity<Pedido>().HasData(SembradoInicial.Pedidos());
        modelo.Entity<DetallePedido>().HasData(SembradoInicial.DetallesPedido());
    }
}
