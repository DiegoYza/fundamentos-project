namespace DarkKitchen.Negocio.DTOs;

/// <summary>
/// Información de un ingrediente cuyo stock está por debajo del umbral crítico.
/// Producida por el GestorInventario para el dashboard.
/// </summary>
public class AlertaStock
{
    /// <summary>Id del ingrediente en alerta.</summary>
    public int IngredienteId { get; set; }

    /// <summary>Nombre del ingrediente.</summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Stock disponible actualmente.</summary>
    public decimal StockActual { get; set; }

    /// <summary>Unidad de medida del ingrediente.</summary>
    public string UnidadMedida { get; set; } = string.Empty;

    /// <summary>Umbral crítico contra el que se comparó.</summary>
    public decimal UmbralCritico { get; set; }
}
