namespace DarkKitchen.Datos.Entidades;

/// <summary>
/// Producto final que se vende al cliente (ej: una hamburguesa).
/// Su composición de insumos se define en la tabla Recetas.
/// </summary>
public class Producto
{
    /// <summary>Llave primaria autoincremental.</summary>
    public int Id { get; set; }

    /// <summary>Nombre del producto.</summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Precio de venta al público.</summary>
    public decimal Precio { get; set; }

    /// <summary>Indica si el producto está disponible para la venta.</summary>
    public bool EstaActivo { get; set; } = true;

    // ----- Propiedades de navegación -----

    /// <summary>Líneas de receta que componen este producto.</summary>
    public ICollection<Receta> Recetas { get; set; } = new List<Receta>();

    /// <summary>Detalles de pedido en los que aparece este producto.</summary>
    public ICollection<DetallePedido> DetallesPedido { get; set; } = new List<DetallePedido>();
}
