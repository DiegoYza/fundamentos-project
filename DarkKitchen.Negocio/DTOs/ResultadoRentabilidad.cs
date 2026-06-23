using DarkKitchen.Negocio.Enums;

namespace DarkKitchen.Negocio.DTOs;

/// <summary>
/// Resultado completo del Informe de Rentabilidad para un rango de tiempo.
/// Producido por el AnalistaFinanciero.
/// Fórmula: RentabilidadNeta = Ingresos - Insumos - Mermas - Gastos + BalanceDelivery.
/// </summary>
public class ResultadoRentabilidad
{
    /// <summary>Rango de tiempo solicitado.</summary>
    public RangoTiempo Rango { get; set; }

    /// <summary>Inicio del rango calculado.</summary>
    public DateTime FechaInicio { get; set; }

    /// <summary>Fin del rango calculado.</summary>
    public DateTime FechaFin { get; set; }

    // ----- Componentes de la fórmula -----

    /// <summary>(+) Ingresos por ventas de productos.</summary>
    public decimal IngresosVentas { get; set; }

    /// <summary>(-) Costo de insumos consumidos por las ventas (CMV).</summary>
    public decimal CostoInsumos { get; set; }

    /// <summary>(-) Costo de las mermas registradas en el rango.</summary>
    public decimal CostoMermas { get; set; }

    /// <summary>(-) Gastos operativos del rango.</summary>
    public decimal GastosOperativos { get; set; }

    /// <summary>(±) Balance del delivery (cobrado - pagado).</summary>
    public decimal BalanceDelivery { get; set; }

    // ----- Resultado y métricas derivadas -----

    /// <summary>Resultado final: rentabilidad neta del rango.</summary>
    public decimal RentabilidadNeta { get; set; }

    /// <summary>Margen bruto = Ingresos - Costo de Insumos.</summary>
    public decimal MargenBruto { get; set; }

    /// <summary>Margen porcentual sobre los ingresos (0 si no hubo ventas).</summary>
    public decimal MargenPorcentaje { get; set; }

    /// <summary>Cantidad de pedidos en el rango.</summary>
    public int CantidadPedidos { get; set; }

    /// <summary>Ticket promedio = Ingresos / CantidadPedidos (0 si no hubo pedidos).</summary>
    public decimal TicketPromedio { get; set; }
}
