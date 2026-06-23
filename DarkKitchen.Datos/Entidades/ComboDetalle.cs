namespace DarkKitchen.Datos.Entidades;

/// <summary>
/// Tabla intermedia que define la composición de un producto tipo COMBO.
/// Un combo (ComboId) está formado por uno o más productos componentes
/// (ProductoComponenteId) en cierta cantidad.
///
/// Regla de descuento de stock: al vender un producto, si existe en ComboDetalle,
/// se itera por sus componentes y se descuentan los insumos de la tabla Recetas
/// de cada componente, multiplicados por la cantidad del componente.
/// </summary>
public class ComboDetalle
{
    /// <summary>Llave primaria autoincremental.</summary>
    public int Id { get; set; }

    /// <summary>Llave foránea al Producto que ES el combo.</summary>
    public int ComboId { get; set; }

    /// <summary>Llave foránea al Producto que actúa como componente del combo.</summary>
    public int ProductoComponenteId { get; set; }

    /// <summary>Cantidad del componente que incluye el combo.</summary>
    public int Cantidad { get; set; }

    // ----- Propiedades de navegación -----

    /// <summary>Producto que representa al combo.</summary>
    public Producto? Combo { get; set; }

    /// <summary>Producto que actúa como componente del combo.</summary>
    public Producto? ProductoComponente { get; set; }
}
