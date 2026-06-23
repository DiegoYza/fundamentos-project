using DarkKitchen.Datos.Contexto;
using DarkKitchen.Datos.Entidades;
using DarkKitchen.Negocio.DTOs;
using DarkKitchen.Negocio.Enums;
using DarkKitchen.Negocio.Utilidades;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.Negocio.Servicios;

/// <summary>
/// ③ SERVICIO ESPECIALIZADO: ANALISTA FINANCIERO. ★ Corazón del sistema.
/// Responsabilidad única: ejecutar las fórmulas de rentabilidad cruzando ventas,
/// costos de recetas, mermas y gastos operativos según los filtros de fecha.
/// El cálculo de rentabilidad es de SOLO LECTURA (no persiste). Delega el balance
/// de delivery en el CoordinadorLogistico (no duplica esa fórmula).
///
/// Por ser su insumo financiero directo, también administra los Gastos Operativos
/// (alta y listado), que luego resta en el informe.
///
/// Fórmula: RentabilidadNeta = Ingresos - Insumos - Mermas - Gastos + BalanceDelivery.
/// </summary>
public class AnalistaFinanciero
{
    private readonly ContextoBaseDatos _contexto;
    private readonly CoordinadorLogistico _coordinadorLogistico;

    public AnalistaFinanciero(ContextoBaseDatos contexto, CoordinadorLogistico coordinadorLogistico)
    {
        _contexto = contexto;
        _coordinadorLogistico = coordinadorLogistico;
    }

    /// <summary>
    /// Genera el Informe de Rentabilidad completo para el rango de tiempo indicado.
    /// </summary>
    public ResultadoRentabilidad GenerarInforme(RangoTiempo rango)
    {
        (DateTime inicio, DateTime fin) = CalculadoraRango.Calcular(rango);

        // 1) Cargar los pedidos del rango con sus detalles.
        List<Pedido> pedidos = _contexto.Pedidos
            .Include(p => p.Detalles)
            .Where(p => p.FechaPedido >= inicio && p.FechaPedido <= fin)
            .ToList();

        // 1) Ingresos por ventas.
        decimal ingresosVentas = pedidos.Sum(p => p.MontoTotal);

        // 2) Costo de insumos (CMV): valoriza las recetas de cada producto vendido.
        decimal costoInsumos = CalcularCostoInsumos(pedidos);

        // 3) Costo de mermas del rango.
        decimal costoMermas = CalcularCostoMermas(inicio, fin);

        // 4) Gastos operativos del rango.
        decimal gastosOperativos = _contexto.GastosOperativos
            .Where(g => g.FechaGasto >= inicio && g.FechaGasto <= fin)
            .Sum(g => (decimal?)g.Monto) ?? 0m;

        // 5) Balance de delivery (delegado en el CoordinadorLogistico).
        ResultadoDelivery delivery = _coordinadorLogistico.CalcularBalanceDelivery(inicio, fin);
        decimal balanceDelivery = delivery.Balance;

        // 6) Rentabilidad neta.
        decimal rentabilidadNeta = ingresosVentas
                                 - costoInsumos
                                 - costoMermas
                                 - gastosOperativos
                                 + balanceDelivery;

        // 7) Métricas derivadas.
        int cantidadPedidos = pedidos.Count;
        decimal margenBruto = ingresosVentas - costoInsumos;
        decimal margenPorcentaje = ingresosVentas > 0
            ? rentabilidadNeta / ingresosVentas * 100m
            : 0m;
        decimal ticketPromedio = cantidadPedidos > 0
            ? ingresosVentas / cantidadPedidos
            : 0m;

        return new ResultadoRentabilidad
        {
            Rango = rango,
            FechaInicio = inicio,
            FechaFin = fin,
            IngresosVentas = ingresosVentas,
            CostoInsumos = costoInsumos,
            CostoMermas = costoMermas,
            GastosOperativos = gastosOperativos,
            BalanceDelivery = balanceDelivery,
            RentabilidadNeta = rentabilidadNeta,
            MargenBruto = margenBruto,
            MargenPorcentaje = margenPorcentaje,
            CantidadPedidos = cantidadPedidos,
            TicketPromedio = ticketPromedio
        };
    }

    /// <summary>
    /// KPIs resumidos para el dashboard (reutiliza la lógica del informe completo).
    /// </summary>
    public KpiDashboard ObtenerKpis(RangoTiempo rango)
    {
        ResultadoRentabilidad informe = GenerarInforme(rango);
        return new KpiDashboard
        {
            Rango = rango,
            Ventas = informe.IngresosVentas,
            CantidadPedidos = informe.CantidadPedidos,
            RentabilidadNeta = informe.RentabilidadNeta
        };
    }

    /// <summary>
    /// Valoriza el costo de los insumos consumidos por los productos vendidos en los pedidos.
    /// Usa la CalculadoraRecetas (combo-aware): para cada detalle obtiene el consumo de
    /// ingredientes y lo valoriza con el CostoPorUnidad de cada uno.
    /// </summary>
    private decimal CalcularCostoInsumos(List<Pedido> pedidos)
    {
        // Costos por ingrediente (una sola lectura).
        Dictionary<int, decimal> costoPorIngrediente =
            _contexto.Ingredientes.ToDictionary(i => i.Id, i => i.CostoPorUnidad);

        decimal total = 0m;

        foreach (Pedido pedido in pedidos)
        {
            foreach (DetallePedido detalle in pedido.Detalles)
            {
                Dictionary<int, decimal> consumo =
                    CalculadoraRecetas.CalcularConsumo(_contexto, detalle.ProductoId, detalle.Cantidad);

                foreach (KeyValuePair<int, decimal> item in consumo)
                {
                    if (costoPorIngrediente.TryGetValue(item.Key, out decimal costo))
                        total += item.Value * costo;
                }
            }
        }

        return total;
    }

    // ----- Gestión de Gastos Operativos (insumo financiero del informe) -----

    /// <summary>Lista los gastos operativos ordenados por fecha descendente.</summary>
    public List<GastoOperativo> ListarGastos()
    {
        return _contexto.GastosOperativos.OrderByDescending(g => g.FechaGasto).ToList();
    }

    /// <summary>Registra un gasto operativo.</summary>
    public GastoOperativo RegistrarGasto(string descripcion, decimal monto, DateTime fechaGasto)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new ArgumentException("La descripción del gasto es obligatoria.", nameof(descripcion));
        if (monto <= 0)
            throw new ArgumentException("El monto debe ser mayor a cero.", nameof(monto));

        var gasto = new GastoOperativo
        {
            Descripcion = descripcion,
            Monto = monto,
            FechaGasto = fechaGasto == default ? DateTime.Now : fechaGasto
        };
        _contexto.GastosOperativos.Add(gasto);
        _contexto.SaveChanges();
        return gasto;
    }

    /// <summary>
    /// Valoriza las mermas registradas en el rango: para cada merma,
    /// (Cantidad * CostoPorUnidad del ingrediente).
    /// </summary>
    private decimal CalcularCostoMermas(DateTime inicio, DateTime fin)
    {
        return (from m in _contexto.Mermas
                join i in _contexto.Ingredientes on m.IngredienteId equals i.Id
                where m.FechaMerma >= inicio && m.FechaMerma <= fin
                select m.Cantidad * i.CostoPorUnidad)
               .Sum();
    }
}
