namespace DarkKitchen.Datos.Entidades;

/// <summary>
/// Gasto operativo del negocio no asociado a insumos ni delivery
/// (ej: luz, gas, alquiler). El AnalistaFinanciero lo resta en la rentabilidad.
/// </summary>
public class GastoOperativo
{
    /// <summary>Llave primaria autoincremental.</summary>
    public int Id { get; set; }

    /// <summary>Descripción del gasto. Ej: "Luz", "Gas", "Alquiler".</summary>
    public string Descripcion { get; set; } = string.Empty;

    /// <summary>Importe del gasto.</summary>
    public decimal Monto { get; set; }

    /// <summary>Fecha en que se registró el gasto.</summary>
    public DateTime FechaGasto { get; set; }
}
