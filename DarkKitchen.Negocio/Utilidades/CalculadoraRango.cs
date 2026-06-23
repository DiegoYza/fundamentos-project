using DarkKitchen.Negocio.Enums;

namespace DarkKitchen.Negocio.Utilidades;

/// <summary>
/// Traduce un <see cref="RangoTiempo"/> a un par de fechas concretas [inicio, fin].
/// </summary>
public static class CalculadoraRango
{
    /// <summary>
    /// Devuelve el rango de fechas correspondiente, tomando como referencia el momento actual.
    /// </summary>
    public static (DateTime inicio, DateTime fin) Calcular(RangoTiempo rango)
    {
        DateTime ahora = DateTime.Now;
        DateTime hoy = ahora.Date;
        DateTime fin = hoy.AddDays(1).AddTicks(-1); // hoy 23:59:59.9999999

        DateTime inicio = rango switch
        {
            RangoTiempo.Hoy => hoy,
            RangoTiempo.EstaSemana => InicioSemana(hoy),
            RangoTiempo.EsteMes => new DateTime(hoy.Year, hoy.Month, 1),
            _ => hoy
        };

        return (inicio, fin);
    }

    /// <summary>Calcula el lunes de la semana de la fecha indicada (semana inicia el lunes).</summary>
    private static DateTime InicioSemana(DateTime fecha)
    {
        // DayOfWeek: domingo = 0, lunes = 1 ... sábado = 6.
        int diasDesdeLunes = ((int)fecha.DayOfWeek + 6) % 7;
        return fecha.AddDays(-diasDesdeLunes);
    }
}
