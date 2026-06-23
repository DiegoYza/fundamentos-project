using DarkKitchen.Datos.Contexto;

namespace DarkKitchen.Negocio.Utilidades;

/// <summary>
/// Calcula el consumo de ingredientes necesario para vender una cantidad de un producto,
/// "explotando" los combos: si el producto existe en ComboDetalle, se recorren sus
/// componentes y se acumula la receta de cada uno multiplicada por su cantidad.
/// Reutilizada por el GestorInventario (descuento de stock) y el AnalistaFinanciero (CMV).
/// </summary>
public static class CalculadoraRecetas
{
    /// <summary>
    /// Devuelve un diccionario IngredienteId → cantidad total consumida para vender
    /// <paramref name="cantidad"/> unidades de <paramref name="productoId"/>.
    /// </summary>
    public static Dictionary<int, decimal> CalcularConsumo(ContextoBaseDatos contexto, int productoId, decimal cantidad)
    {
        var acumulado = new Dictionary<int, decimal>();
        Acumular(contexto, productoId, cantidad, acumulado);
        return acumulado;
    }

    private static void Acumular(ContextoBaseDatos contexto, int productoId, decimal cantidad, Dictionary<int, decimal> acumulado)
    {
        // ¿Es un combo? -> explotar componentes.
        var componentes = contexto.ComboDetalles
            .Where(c => c.ComboId == productoId)
            .ToList();

        if (componentes.Count > 0)
        {
            foreach (var componente in componentes)
                Acumular(contexto, componente.ProductoComponenteId, cantidad * componente.Cantidad, acumulado);
            return;
        }

        // Producto simple -> leer su receta directa.
        var recetas = contexto.Recetas
            .Where(r => r.ProductoId == productoId)
            .ToList();

        foreach (var receta in recetas)
        {
            decimal consumo = receta.CantidadRequerida * cantidad;
            acumulado[receta.IngredienteId] = acumulado.GetValueOrDefault(receta.IngredienteId) + consumo;
        }
    }
}
