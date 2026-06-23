using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DarkKitchen.Datos.Entidades;
using DarkKitchen.Negocio.Infraestructura;
using DarkKitchen.WinForms.Tema;

namespace DarkKitchen.WinForms.Formularios;

/// <summary>
/// Pantalla de toma de pedidos por WhatsApp. Arma el carrito en memoria y, al confirmar,
/// delega en el ProcesadorPedidos (que asocia al cliente, congela precios, calcula el
/// total y dispara el descuento de stock por receta vía GestorInventario).
/// </summary>
public partial class FormPedidos : Form
{
    /// <summary>Línea del carrito en construcción (vista). No es una entidad persistida.</summary>
    private sealed class LineaPedido
    {
        public int ProductoId { get; set; }
        public string Producto { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => PrecioUnitario * Cantidad;
    }

    private readonly BindingList<LineaPedido> _carrito = new();

    public FormPedidos()
    {
        InitializeComponent();
        AplicarTema();
        Load += (_, _) => Inicializar();
    }

    private void AplicarTema()
    {
        EstiloControles.EstilizarFormulario(this);
        lblTitulo.ForeColor = ColoresDark.AcentoPrimario;
        lblSecProd.ForeColor = ColoresDark.TextoPrincipal;
        lblSecDelivery.ForeColor = ColoresDark.TextoPrincipal;
        lblTotal.ForeColor = ColoresDark.Positivo;

        foreach (var t in new[] { txtTelefono, txtNombre, txtDireccion, txtCobrado, txtPagado })
            EstiloControles.EstilizarCampo(t);

        cboProducto.BackColor = ColoresDark.FondoCampo;
        cboProducto.ForeColor = ColoresDark.TextoPrincipal;
        cboProducto.FlatStyle = FlatStyle.Flat;

        EstiloControles.EstilizarBotonSecundario(btnBuscar);
        EstiloControles.EstilizarBotonSecundario(btnAgregarLinea);
        EstiloControles.EstilizarBotonSecundario(btnQuitarLinea);
        EstiloControles.EstilizarBotonPrimario(btnConfirmar);
        EstiloControles.EstilizarBotonSecundario(btnCancelar);
        EstiloControles.EstilizarGrilla(dgvDetalle);
    }

    private void Inicializar()
    {
        dgvDetalle.AutoGenerateColumns = true;
        dgvDetalle.DataSource = _carrito;

        using ContenedorServicios servicios = FabricaServicios.CrearContenedor();
        var productos = servicios.Pedidos.ListarProductosActivos();
        cboProducto.DataSource = productos;
        cboProducto.DisplayMember = nameof(Producto.Nombre);
        cboProducto.ValueMember = nameof(Producto.Id);

        if (productos.Count == 0)
            Aviso("No hay productos activos. Cárguelos en 'Productos / Recetas' antes de tomar pedidos.");

        ActualizarTotal();
    }

    private void btnBuscar_Click(object? sender, EventArgs e)
    {
        string telefono = txtTelefono.Text.Trim();
        if (string.IsNullOrWhiteSpace(telefono))
        {
            Aviso("Ingrese un teléfono para buscar.");
            return;
        }

        using ContenedorServicios servicios = FabricaServicios.CrearContenedor();
        Cliente? cliente = servicios.Pedidos.BuscarClientePorTelefono(telefono);

        if (cliente is null)
        {
            Aviso("Cliente nuevo: complete nombre y dirección. Se creará al confirmar el pedido.");
            txtNombre.Focus();
        }
        else
        {
            txtNombre.Text = cliente.NombreCompleto;
            txtDireccion.Text = cliente.Direccion;
        }
    }

    private void btnAgregarLinea_Click(object? sender, EventArgs e)
    {
        if (cboProducto.SelectedItem is not Producto producto)
        {
            Aviso("Seleccione un producto.");
            return;
        }

        int cantidad = (int)numCantidad.Value;

        // Si el producto ya está en el carrito, acumula la cantidad.
        LineaPedido? existente = _carrito.FirstOrDefault(l => l.ProductoId == producto.Id);
        if (existente is not null)
        {
            existente.Cantidad += cantidad;
            _carrito.ResetBindings();
        }
        else
        {
            _carrito.Add(new LineaPedido
            {
                ProductoId = producto.Id,
                Producto = producto.Nombre,
                Cantidad = cantidad,
                PrecioUnitario = producto.Precio
            });
        }

        ActualizarTotal();
    }

    private void btnQuitarLinea_Click(object? sender, EventArgs e)
    {
        if (dgvDetalle.CurrentRow?.DataBoundItem is LineaPedido linea)
        {
            _carrito.Remove(linea);
            ActualizarTotal();
        }
    }

    private void btnConfirmar_Click(object? sender, EventArgs e)
    {
        if (_carrito.Count == 0)
        {
            Aviso("El pedido no tiene productos.");
            return;
        }
        if (string.IsNullOrWhiteSpace(txtTelefono.Text))
        {
            Aviso("El teléfono del cliente es obligatorio.");
            return;
        }
        if (!TryDecimal(txtCobrado.Text, out decimal cobrado) || !TryDecimal(txtPagado.Text, out decimal pagado))
        {
            Aviso("Montos de delivery inválidos.");
            return;
        }

        try
        {
            using ContenedorServicios servicios = FabricaServicios.CrearContenedor();

            // 1) Registrar / asociar al cliente.
            Cliente cliente = servicios.Pedidos.RegistrarOAsociarCliente(
                txtTelefono.Text.Trim(), txtNombre.Text.Trim(), txtDireccion.Text.Trim());

            // 2) Armar el pedido y sus detalles (el precio lo congela el servicio).
            var pedido = new Pedido
            {
                ClienteId = cliente.Id,
                FechaPedido = DateTime.Now,
                CostoDeliveryCobrado = cobrado,
                PagoMotorizado = pagado
            };

            List<DetallePedido> detalles = _carrito.Select(l => new DetallePedido
            {
                ProductoId = l.ProductoId,
                Cantidad = l.Cantidad
            }).ToList();

            // 3) Confirmar (transaccional: valida y descuenta stock por receta).
            Pedido confirmado = servicios.Pedidos.ConfirmarPedido(pedido, detalles);

            MessageBox.Show(
                $"Pedido #{confirmado.Id} confirmado.\nTotal: {FormatadorMoneda.FormatearSoles(confirmado.MontoTotal)}\nStock descontado correctamente.",
                "Pedido confirmado", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            // Por ejemplo: "Stock insuficiente de 'Tomate'..."
            MessageBox.Show(ex.Message, "No se pudo confirmar el pedido",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ActualizarTotal()
    {
        decimal total = _carrito.Sum(l => l.Subtotal);
        lblTotal.Text = $"TOTAL: {FormatadorMoneda.FormatearSoles(total)}";
    }

    private static bool TryDecimal(string texto, out decimal valor)
    {
        return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out valor)
            || decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out valor);
    }

    private void btnCancelar_Click(object? sender, EventArgs e) => Close();

    private void Aviso(string mensaje) =>
        MessageBox.Show(mensaje, "Pedidos", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
