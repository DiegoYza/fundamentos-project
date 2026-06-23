namespace DarkKitchen.Datos.Entidades;

/// <summary>
/// Pérdida física de un ingrediente, registrada manualmente por el usuario
/// (ej: producto vencido, quemado, caído). El GestorInventario descuenta el stock.
/// </summary>
public class Merma
{
    /// <summary>Llave primaria autoincremental.</summary>
    public int Id { get; set; }

    /// <summary>Llave foránea al Ingrediente afectado.</summary>
    public int IngredienteId { get; set; }

    /// <summary>Cantidad perdida (en la unidad de medida del ingrediente).</summary>
    public decimal Cantidad { get; set; }

    /// <summary>Fecha y hora en que se registró la merma.</summary>
    public DateTime FechaMerma { get; set; }

    /// <summary>Motivo de la pérdida. Ej: "Vencido", "Quemado", "Caída".</summary>
    public string? Motivo { get; set; }

    // ----- Propiedades de navegación -----

    /// <summary>Ingrediente afectado por la merma.</summary>
    public Ingrediente? Ingrediente { get; set; }
}
