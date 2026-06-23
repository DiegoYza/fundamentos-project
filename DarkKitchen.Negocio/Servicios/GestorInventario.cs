using DarkKitchen.Datos.Contexto;
using DarkKitchen.Datos.Entidades;
using DarkKitchen.Negocio.DTOs;
using DarkKitchen.Negocio.Utilidades;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.Negocio.Servicios;

/// <summary>
/// ① SERVICIO ESPECIALIZADO: GESTOR DE INVENTARIO.
/// Responsabilidad única: alterar el stock de ingredientes, procesar mermas
/// manuales y evaluar alertas de stock crítico.
/// Es el ÚNICO servicio que modifica <see cref="Ingrediente.StockActual"/>.
/// </summary>
public class GestorInventario
{
    private readonly ContextoBaseDatos _contexto;

    public GestorInventario(ContextoBaseDatos contexto)
    {
        _contexto = contexto;
    }

    /// <summary>Lista todos los ingredientes ordenados por nombre (para las vistas).</summary>
    public List<Ingrediente> ListarIngredientes()
    {
        return _contexto.Ingredientes.OrderBy(i => i.Nombre).ToList();
    }

    /// <summary>
    /// Da de alta un nuevo ingrediente en el inventario con su stock inicial.
    /// </summary>
    public Ingrediente CrearIngrediente(string nombre, decimal stockInicial, string unidadMedida, decimal costoPorUnidad)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del ingrediente es obligatorio.", nameof(nombre));
        if (stockInicial < 0)
            throw new ArgumentException("El stock inicial no puede ser negativo.", nameof(stockInicial));
        if (costoPorUnidad < 0)
            throw new ArgumentException("El costo por unidad no puede ser negativo.", nameof(costoPorUnidad));

        var ingrediente = new Ingrediente
        {
            Nombre = nombre,
            StockActual = stockInicial,
            UnidadMedida = string.IsNullOrWhiteSpace(unidadMedida) ? "u" : unidadMedida,
            CostoPorUnidad = costoPorUnidad
        };
        _contexto.Ingredientes.Add(ingrediente);
        _contexto.SaveChanges();
        return ingrediente;
    }

    /// <summary>
    /// Recorre los detalles de un pedido y acumula cuánto se consume de cada ingrediente.
    /// Usa la CalculadoraRecetas, que explota los combos a sus componentes.
    /// Clave = IngredienteId, Valor = cantidad total a descontar.
    /// </summary>
    public Dictionary<int, decimal> CalcularConsumoIngredientes(IEnumerable<DetallePedido> detalles)
    {
        var consumo = new Dictionary<int, decimal>();

        foreach (DetallePedido detalle in detalles)
        {
            Dictionary<int, decimal> parcial =
                CalculadoraRecetas.CalcularConsumo(_contexto, detalle.ProductoId, detalle.Cantidad);

            foreach (KeyValuePair<int, decimal> item in parcial)
                consumo[item.Key] = consumo.GetValueOrDefault(item.Key) + item.Value;
        }

        return consumo;
    }

    /// <summary>
    /// Pre-valida (en seco) que haya stock suficiente para todos los detalles del pedido.
    /// Lanza <see cref="InvalidOperationException"/> si algún ingrediente es insuficiente.
    /// No modifica datos.
    /// </summary>
    public void ValidarStockSuficiente(IEnumerable<DetallePedido> detalles)
    {
        Dictionary<int, decimal> consumo = CalcularConsumoIngredientes(detalles);

        foreach (KeyValuePair<int, decimal> item in consumo)
        {
            Ingrediente? ingrediente = _contexto.Ingredientes.Find(item.Key);
            if (ingrediente is null)
                throw new InvalidOperationException($"No existe el ingrediente con Id {item.Key}.");

            if (ingrediente.StockActual < item.Value)
                throw new InvalidOperationException(
                    $"Stock insuficiente de '{ingrediente.Nombre}'. " +
                    $"Requerido: {item.Value} {ingrediente.UnidadMedida}, " +
                    $"disponible: {ingrediente.StockActual} {ingrediente.UnidadMedida}.");
        }
    }

    /// <summary>
    /// Descuenta del stock los ingredientes consumidos por los detalles de un pedido.
    /// NO llama a SaveChanges: el ProcesadorPedidos controla la transacción y el guardado.
    /// </summary>
    public void DescontarStockPorVenta(IEnumerable<DetallePedido> detalles)
    {
        Dictionary<int, decimal> consumo = CalcularConsumoIngredientes(detalles);

        foreach (KeyValuePair<int, decimal> item in consumo)
        {
            Ingrediente? ingrediente = _contexto.Ingredientes.Find(item.Key);
            if (ingrediente is null)
                throw new InvalidOperationException($"No existe el ingrediente con Id {item.Key}.");

            ingrediente.StockActual -= item.Value;
        }
    }

    /// <summary>
    /// Registra una merma manual y descuenta el stock del ingrediente afectado.
    /// Operación transaccional autónoma (se llama directamente desde la UI).
    /// </summary>
    public Merma RegistrarMerma(int ingredienteId, decimal cantidad, string? motivo)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad de merma debe ser mayor a cero.", nameof(cantidad));

        Ingrediente? ingrediente = _contexto.Ingredientes.Find(ingredienteId)
            ?? throw new InvalidOperationException($"No existe el ingrediente con Id {ingredienteId}.");

        using var transaccion = _contexto.Database.BeginTransaction();
        try
        {
            var merma = new Merma
            {
                IngredienteId = ingredienteId,
                Cantidad = cantidad,
                FechaMerma = DateTime.Now,
                Motivo = motivo
            };
            _contexto.Mermas.Add(merma);

            // Modo permisivo: no se permite stock negativo, pero sí llegar a 0.
            ingrediente.StockActual -= cantidad;
            if (ingrediente.StockActual < 0)
                ingrediente.StockActual = 0;

            _contexto.SaveChanges();
            transaccion.Commit();
            return merma;
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
    }

    /// <summary>
    /// Devuelve la lista de ingredientes cuyo stock está en o por debajo del umbral crítico.
    /// </summary>
    public List<AlertaStock> ObtenerAlertasStock(decimal umbralCritico)
    {
        return _contexto.Ingredientes
            .Where(i => i.StockActual <= umbralCritico)
            .OrderBy(i => i.StockActual)
            .Select(i => new AlertaStock
            {
                IngredienteId = i.Id,
                Nombre = i.Nombre,
                StockActual = i.StockActual,
                UnidadMedida = i.UnidadMedida,
                UmbralCritico = umbralCritico
            })
            .ToList();
    }
}
