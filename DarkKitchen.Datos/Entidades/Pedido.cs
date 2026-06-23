namespace DarkKitchen.Datos.Entidades;

/// <summary>
/// Pedido confirmado de un cliente. Incluye los montos de delivery para que
/// el CoordinadorLogistico pueda calcular el balance de reparto.
/// </summary>
public class Pedido
{
    /// <summary>Llave primaria autoincremental.</summary>
    public int Id { get; set; }

    /// <summary>Llave foránea al Cliente que realizó el pedido.</summary>
    public int ClienteId { get; set; }

    /// <summary>Fecha y hora en que se confirmó el pedido.</summary>
    public DateTime FechaPedido { get; set; }

    /// <summary>Monto total de los productos (suma de los detalles).</summary>
    public decimal MontoTotal { get; set; }

    /// <summary>Importe de delivery cobrado al cliente.</summary>
    public decimal CostoDeliveryCobrado { get; set; }

    /// <summary>Importe pagado al repartidor (motorizado) por este pedido.</summary>
    public decimal PagoMotorizado { get; set; }

    /// <summary>Notas o indicaciones del cliente (ej: "sin ensalada, full cremas").</summary>
    public string? Notas { get; set; }

    /// <summary>Estado del pedido. Ej: "Pendiente", "Entregado".</summary>
    public string Estado { get; set; } = "Pendiente";

    // ----- Propiedades de navegación -----

    /// <summary>Cliente que realizó el pedido.</summary>
    public Cliente? Cliente { get; set; }

    /// <summary>Líneas de detalle (productos) del pedido.</summary>
    public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
}
