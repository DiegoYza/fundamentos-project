using DarkKitchen.Negocio.Enums;

namespace DarkKitchen.Negocio.DTOs;

/// <summary>
/// Indicadores clave (KPIs) financieros para el panel principal (dashboard).
/// Producido por el AnalistaFinanciero.
/// </summary>
public class KpiDashboard
{
    /// <summary>Rango de tiempo de los indicadores.</summary>
    public RangoTiempo Rango { get; set; }

    /// <summary>Total de ventas del rango.</summary>
    public decimal Ventas { get; set; }

    /// <summary>Cantidad de pedidos del rango.</summary>
    public int CantidadPedidos { get; set; }

    /// <summary>Rentabilidad neta del rango.</summary>
    public decimal RentabilidadNeta { get; set; }
}
