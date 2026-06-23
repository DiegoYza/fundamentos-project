namespace DarkKitchen.Datos.Entidades;

/// <summary>
/// Tabla puente que relaciona un Producto con los Ingredientes que consume.
/// Cada fila indica cuánto de un ingrediente se necesita para una unidad del producto.
/// El GestorInventario lee estas filas para descontar el stock al confirmar una venta.
/// </summary>
public class Receta
{
    /// <summary>Llave primaria autoincremental.</summary>
    public int Id { get; set; }

    /// <summary>Llave foránea al Producto.</summary>
    public int ProductoId { get; set; }

    /// <summary>Llave foránea al Ingrediente.</summary>
    public int IngredienteId { get; set; }

    /// <summary>Cantidad del ingrediente que consume UNA unidad del producto.</summary>
    public decimal CantidadRequerida { get; set; }

    // ----- Propiedades de navegación -----

    /// <summary>Producto al que pertenece esta línea de receta.</summary>
    public Producto? Producto { get; set; }

    /// <summary>Ingrediente consumido en esta línea de receta.</summary>
    public Ingrediente? Ingrediente { get; set; }
}
