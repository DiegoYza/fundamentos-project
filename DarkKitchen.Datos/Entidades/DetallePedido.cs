namespace DarkKitchen.Datos.Entidades;

/// <summary>
/// Línea de detalle de un pedido: un producto, su cantidad y el precio
/// congelado al momento de la venta.
/// </summary>
public class DetallePedido
{
    /// <summary>Llave primaria autoincremental.</summary>
    public int Id { get; set; }

    /// <summary>Llave foránea al Pedido al que pertenece.</summary>
    public int PedidoId { get; set; }

    /// <summary>Llave foránea al Producto vendido.</summary>
    public int ProductoId { get; set; }

    /// <summary>Cantidad de unidades del producto.</summary>
    public int Cantidad { get; set; }

    /// <summary>Precio unitario congelado al momento de la venta.</summary>
    public decimal PrecioUnitario { get; set; }

    // ----- Propiedades de navegación -----

    /// <summary>Pedido al que pertenece este detalle.</summary>
    public Pedido? Pedido { get; set; }

    /// <summary>Producto vendido en esta línea.</summary>
    public Producto? Producto { get; set; }
}
