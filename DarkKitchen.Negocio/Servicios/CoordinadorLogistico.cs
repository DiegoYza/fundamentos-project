using DarkKitchen.Datos.Contexto;
using DarkKitchen.Negocio.DTOs;

namespace DarkKitchen.Negocio.Servicios;

/// <summary>
/// ④ SERVICIO ESPECIALIZADO: COORDINADOR LOGÍSTICO.
/// Responsabilidad única: medir el balance del delivery en un rango de fechas
/// (CostoDeliveryCobrado vs. PagoMotorizado). No conoce ventas ni recetas.
/// Provee el dato al AnalistaFinanciero. Es de solo lectura.
/// </summary>
public class CoordinadorLogistico
{
    private readonly ContextoBaseDatos _contexto;

    public CoordinadorLogistico(ContextoBaseDatos contexto)
    {
        _contexto = contexto;
    }

    /// <summary>
    /// Calcula el balance de delivery de los pedidos cuyo FechaPedido está en [inicio, fin].
    /// Balance = total cobrado a clientes - total pagado a motorizados.
    /// </summary>
    public ResultadoDelivery CalcularBalanceDelivery(DateTime inicio, DateTime fin)
    {
        var pedidosDelRango = _contexto.Pedidos
            .Where(p => p.FechaPedido >= inicio && p.FechaPedido <= fin);

        return new ResultadoDelivery
        {
            TotalCobrado = pedidosDelRango.Sum(p => (decimal?)p.CostoDeliveryCobrado) ?? 0m,
            TotalPagado = pedidosDelRango.Sum(p => (decimal?)p.PagoMotorizado) ?? 0m
        };
    }
}
