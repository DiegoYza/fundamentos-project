namespace DarkKitchen.WinForms.Tema;

/// <summary>Utilidad para formatear valores monetarios con el símbolo de soles (S/).</summary>
public static class FormatadorMoneda
{
    /// <summary>Formatea un valor decimal como moneda en soles con 2 decimales.</summary>
    public static string FormatearSoles(decimal valor)
    {
        return $"S/ {valor:N2}";
    }

    /// <summary>Formatea un valor decimal como moneda en soles sin decimales.</summary>
    public static string FormatearSolesSinDecimales(decimal valor)
    {
        return $"S/ {valor:N0}";
    }
}
