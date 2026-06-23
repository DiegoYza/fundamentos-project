using DarkKitchen.Datos.Contexto;
using DarkKitchen.Datos.Entidades;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.Negocio.Servicios;

/// <summary>
/// ② SERVICIO ESPECIALIZADO: PROCESADOR DE PEDIDOS.
/// Responsabilidad única: recibir la orden de WhatsApp, registrar/asociar al cliente,
/// calcular los totales y DISPARAR el descuento de insumos delegando en el GestorInventario.
/// No conoce CÓMO se descuenta el stock; solo se lo pide al GestorInventario.
/// </summary>
public class ProcesadorPedidos
{
    private readonly ContextoBaseDatos _contexto;
    private readonly GestorInventario _gestorInventario;

    public ProcesadorPedidos(ContextoBaseDatos contexto, GestorInventario gestorInventario)
    {
        _contexto = contexto;
        _gestorInventario = gestorInventario;
    }

    // ----- Catálogo de productos y recetas (alimenta la toma de pedidos) -----

    /// <summary>Lista todos los productos ordenados por nombre.</summary>
    public List<Producto> ListarProductos()
    {
        return _contexto.Productos.OrderBy(p => p.Nombre).ToList();
    }

    /// <summary>Lista solo los productos activos (vendibles).</summary>
    public List<Producto> ListarProductosActivos()
    {
        return _contexto.Productos.Where(p => p.EstaActivo).OrderBy(p => p.Nombre).ToList();
    }

    /// <summary>Da de alta un nuevo producto.</summary>
    public Producto CrearProducto(string nombre, decimal precio, bool estaActivo)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del producto es obligatorio.", nameof(nombre));
        if (precio < 0)
            throw new ArgumentException("El precio no puede ser negativo.", nameof(precio));

        var producto = new Producto { Nombre = nombre, Precio = precio, EstaActivo = estaActivo };
        _contexto.Productos.Add(producto);
        _contexto.SaveChanges();
        return producto;
    }

    /// <summary>Lista las líneas de receta de un producto (con su ingrediente).</summary>
    public List<Receta> ListarRecetas(int productoId)
    {
        return _contexto.Recetas
            .Include(r => r.Ingrediente)
            .Where(r => r.ProductoId == productoId)
            .ToList();
    }

    /// <summary>Agrega una línea de receta (ingrediente + cantidad) a un producto.</summary>
    public Receta AgregarReceta(int productoId, int ingredienteId, decimal cantidadRequerida)
    {
        if (cantidadRequerida <= 0)
            throw new ArgumentException("La cantidad requerida debe ser mayor a cero.", nameof(cantidadRequerida));

        bool productoExiste = _contexto.Productos.Any(p => p.Id == productoId);
        if (!productoExiste)
            throw new InvalidOperationException("El producto indicado no existe.");

        bool ingredienteExiste = _contexto.Ingredientes.Any(i => i.Id == ingredienteId);
        if (!ingredienteExiste)
            throw new InvalidOperationException("El ingrediente indicado no existe.");

        var receta = new Receta
        {
            ProductoId = productoId,
            IngredienteId = ingredienteId,
            CantidadRequerida = cantidadRequerida
        };
        _contexto.Recetas.Add(receta);
        _contexto.SaveChanges();
        return receta;
    }

    /// <summary>Busca un cliente por su teléfono. Devuelve null si no existe.</summary>
    public Cliente? BuscarClientePorTelefono(string telefono)
    {
        return _contexto.Clientes.FirstOrDefault(c => c.Telefono == telefono);
    }

    /// <summary>
    /// Busca un cliente por su teléfono. Si existe, actualiza sus datos; si no, lo crea.
    /// Devuelve el cliente persistido (con Id asignado).
    /// </summary>
    public Cliente RegistrarOAsociarCliente(string telefono, string? nombreCompleto, string? direccion)
    {
        if (string.IsNullOrWhiteSpace(telefono))
            throw new ArgumentException("El teléfono del cliente es obligatorio.", nameof(telefono));

        Cliente? cliente = _contexto.Clientes.FirstOrDefault(c => c.Telefono == telefono);

        if (cliente is null)
        {
            cliente = new Cliente
            {
                Telefono = telefono,
                NombreCompleto = nombreCompleto,
                Direccion = direccion
            };
            _contexto.Clientes.Add(cliente);
        }
        else
        {
            // Actualiza datos si llegaron nuevos.
            if (!string.IsNullOrWhiteSpace(nombreCompleto)) cliente.NombreCompleto = nombreCompleto;
            if (!string.IsNullOrWhiteSpace(direccion)) cliente.Direccion = direccion;
        }

        _contexto.SaveChanges();
        return cliente;
    }

    /// <summary>
    /// Confirma un pedido de forma transaccional (todo o nada):
    /// 1) valida productos activos, 2) pre-valida stock, 3) congela precios y calcula total,
    /// 4) guarda pedido y detalles, 5) delega el descuento de stock al GestorInventario,
    /// 6) confirma. Si algo falla, revierte todo.
    /// </summary>
    public Pedido ConfirmarPedido(Pedido pedido, List<DetallePedido> detalles)
    {
        if (detalles is null || detalles.Count == 0)
            throw new ArgumentException("El pedido debe tener al menos un detalle.", nameof(detalles));

        using var transaccion = _contexto.Database.BeginTransaction();
        try
        {
            // 1) Validar productos y congelar el precio unitario actual.
            foreach (DetallePedido detalle in detalles)
            {
                Producto producto = _contexto.Productos.Find(detalle.ProductoId)
                    ?? throw new InvalidOperationException(
                        $"No existe el producto con Id {detalle.ProductoId}.");

                if (!producto.EstaActivo)
                    throw new InvalidOperationException(
                        $"El producto '{producto.Nombre}' no está activo y no puede venderse.");

                if (detalle.Cantidad <= 0)
                    throw new InvalidOperationException(
                        $"La cantidad de '{producto.Nombre}' debe ser mayor a cero.");

                // Precio congelado al momento de la venta.
                detalle.PrecioUnitario = producto.Precio;
            }

            // 2) Pre-validar stock (delegado en el GestorInventario).
            _gestorInventario.ValidarStockSuficiente(detalles);

            // 3) Calcular el monto total del pedido.
            pedido.MontoTotal = detalles.Sum(d => d.PrecioUnitario * d.Cantidad);
            if (pedido.FechaPedido == default)
                pedido.FechaPedido = DateTime.Now;
            if (string.IsNullOrWhiteSpace(pedido.Estado))
                pedido.Estado = "Entregado";
            pedido.Detalles = detalles;

            // 4) Guardar pedido y detalles.
            _contexto.Pedidos.Add(pedido);
            _contexto.SaveChanges();

            // 5) Descontar stock (delegado en el GestorInventario).
            _gestorInventario.DescontarStockPorVenta(detalles);
            _contexto.SaveChanges();

            // 6) Confirmar transacción.
            transaccion.Commit();
            return pedido;
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
    }
}
