namespace DarkKitchen.Datos.Entidades;

/// <summary>
/// Insumo de cocina con control de stock (ej: carne, pan, queso).
/// El stock solo debe ser modificado por el GestorInventario de la capa de Negocio.
/// </summary>
public class Ingrediente
{
    /// <summary>Llave primaria autoincremental.</summary>
    public int Id { get; set; }

    /// <summary>Nombre del ingrediente.</summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Cantidad disponible en stock (admite fracciones: kg, litros, etc.).</summary>
    public decimal StockActual { get; set; }

    /// <summary>Unidad de medida. Ej: "kg", "g", "L", "ml", "unidad".</summary>
    public string UnidadMedida { get; set; } = string.Empty;

    /// <summary>Costo de adquisición por cada unidad de medida.</summary>
    public decimal CostoPorUnidad { get; set; }

    // ----- Propiedades de navegación -----

    /// <summary>Recetas en las que se utiliza este ingrediente.</summary>
    public ICollection<Receta> Recetas { get; set; } = new List<Receta>();

    /// <summary>Mermas (pérdidas físicas) registradas para este ingrediente.</summary>
    public ICollection<Merma> Mermas { get; set; } = new List<Merma>();
}
