namespace DarkKitchen.Negocio.DTOs;

/// <summary>
/// Resultado del balance de delivery en un rango de fechas.
/// Producido exclusivamente por el CoordinadorLogistico.
/// </summary>
public class ResultadoDelivery
{
    /// <summary>Suma de lo cobrado a los clientes por delivery.</summary>
    public decimal TotalCobrado { get; set; }

    /// <summary>Suma de lo pagado a los repartidores (motorizados).</summary>
    public decimal TotalPagado { get; set; }

    /// <summary>Balance neto del delivery (cobrado - pagado).</summary>
    public decimal Balance => TotalCobrado - TotalPagado;
}
