namespace DarkKitchen.Negocio.Enums;

/// <summary>
/// Rango de tiempo para filtrar el Informe de Rentabilidad y los KPIs.
/// </summary>
public enum RangoTiempo
{
    /// <summary>Desde hoy 00:00 hasta hoy 23:59:59.</summary>
    Hoy,

    /// <summary>Desde el lunes de la semana actual hasta ahora.</summary>
    EstaSemana,

    /// <summary>Desde el día 1 del mes actual hasta ahora.</summary>
    EsteMes
}
