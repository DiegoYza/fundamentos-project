using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DarkKitchen.Datos.Entidades;
using DarkKitchen.Negocio.Infraestructura;
using DarkKitchen.WinForms.Tema;

namespace DarkKitchen.WinForms.Formularios;

/// <summary>
/// Alta de productos y composición de sus recetas (ingrediente + cantidad).
/// Conectado al ProcesadorPedidos (catálogo) y al GestorInventario (ingredientes).
/// </summary>
public partial class FormProductos : Form
{
    public FormProductos()
    {
        InitializeComponent();
        AplicarTema();
        Load += (_, _) => RefrescarTodo();
    }

    private void AplicarTema()
    {
        EstiloControles.EstilizarFormulario(this);
        lblTitulo.ForeColor = ColoresDark.AcentoPrimario;
        lblSecReceta.ForeColor = ColoresDark.AcentoPrimario;
        EstiloControles.EstilizarGrilla(dgvProductos);
        EstiloControles.EstilizarGrilla(dgvRecetas);

        foreach (var t in new[] { txtNombre, txtPrecio, txtCantidad })
            EstiloControles.EstilizarCampo(t);

        foreach (var cbo in new[] { cboProducto, cboIngrediente })
        {
            cbo.BackColor = ColoresDark.FondoCampo;
            cbo.ForeColor = ColoresDark.TextoPrincipal;
            cbo.FlatStyle = FlatStyle.Flat;
        }

        EstiloControles.EstilizarBotonPrimario(btnAgregarProd);
        EstiloControles.EstilizarBotonPrimario(btnAgregarReceta);
    }

    private void RefrescarTodo()
    {
        using ContenedorServicios servicios = FabricaServicios.CrearContenedor();

        var productos = servicios.Pedidos.ListarProductos();
        dgvProductos.DataSource = productos.Select(p => new
        {
            p.Id,
            p.Nombre,
            p.Precio,
            Activo = p.EstaActivo ? "Sí" : "No"
        }).ToList();

        cboProducto.DataSource = productos;
        cboProducto.DisplayMember = nameof(Producto.Nombre);
        cboProducto.ValueMember = nameof(Producto.Id);

        var ingredientes = servicios.Inventario.ListarIngredientes();
        cboIngrediente.DataSource = ingredientes;
        cboIngrediente.DisplayMember = nameof(Ingrediente.Nombre);
        cboIngrediente.ValueMember = nameof(Ingrediente.Id);

        RefrescarRecetas();
    }

    private void RefrescarRecetas()
    {
        if (cboProducto.SelectedValue is not int productoId)
        {
            dgvRecetas.DataSource = null;
            return;
        }

        using ContenedorServicios servicios = FabricaServicios.CrearContenedor();
        var recetas = servicios.Pedidos.ListarRecetas(productoId);
        dgvRecetas.DataSource = recetas.Select(r => new
        {
            Ingrediente = r.Ingrediente?.Nombre ?? "(?)",
            CantidadRequerida = r.CantidadRequerida,
            Unidad = r.Ingrediente?.UnidadMedida ?? ""
        }).ToList();
    }

    private void cboProducto_SelectedIndexChanged(object? sender, EventArgs e) => RefrescarRecetas();

    private void btnAgregarProd_Click(object? sender, EventArgs e)
    {
        if (!TryDecimal(txtPrecio.Text, out decimal precio))
        {
            Aviso("Precio inválido.");
            return;
        }

        try
        {
            using ContenedorServicios servicios = FabricaServicios.CrearContenedor();
            servicios.Pedidos.CrearProducto(txtNombre.Text.Trim(), precio, chkActivo.Checked);

            txtNombre.Clear();
            txtPrecio.Clear();
            RefrescarTodo();
        }
        catch (Exception ex)
        {
            Aviso(ex.Message);
        }
    }

    private void btnAgregarReceta_Click(object? sender, EventArgs e)
    {
        if (cboProducto.SelectedValue is not int productoId)
        {
            Aviso("Seleccione un producto.");
            return;
        }
        if (cboIngrediente.SelectedValue is not int ingredienteId)
        {
            Aviso("Seleccione un ingrediente. (Cargue ingredientes en Inventario primero.)");
            return;
        }
        if (!TryDecimal(txtCantidad.Text, out decimal cantidad) || cantidad <= 0)
        {
            Aviso("Cantidad requerida inválida.");
            return;
        }

        try
        {
            using ContenedorServicios servicios = FabricaServicios.CrearContenedor();
            servicios.Pedidos.AgregarReceta(productoId, ingredienteId, cantidad);

            txtCantidad.Clear();
            RefrescarRecetas();
        }
        catch (Exception ex)
        {
            Aviso(ex.Message);
        }
    }

    private static bool TryDecimal(string texto, out decimal valor)
    {
        return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out valor)
            || decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out valor);
    }

    private void Aviso(string mensaje) =>
        MessageBox.Show(mensaje, "Productos", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
