namespace DarkKitchen.Datos.Entidades;

/// <summary>
/// Cliente que realiza pedidos por WhatsApp. Se identifica por su teléfono.
/// </summary>
public class Cliente
{
    /// <summary>Llave primaria autoincremental.</summary>
    public int Id { get; set; }

    /// <summary>Teléfono del cliente (identificador de WhatsApp).</summary>
    public string Telefono { get; set; } = string.Empty;

    /// <summary>Nombre completo del cliente.</summary>
    public string? NombreCompleto { get; set; }

    /// <summary>Dirección de entrega del cliente.</summary>
    public string? Direccion { get; set; }

    // ----- Propiedades de navegación -----

    /// <summary>Pedidos realizados por este cliente.</summary>
    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
