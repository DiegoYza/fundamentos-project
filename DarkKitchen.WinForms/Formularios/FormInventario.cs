using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DarkKitchen.Datos.Entidades;
using DarkKitchen.Negocio.Infraestructura;
using DarkKitchen.WinForms.Tema;

namespace DarkKitchen.WinForms.Formularios;

/// <summary>
/// Control de insumos (alta y consulta de ingredientes) y registro manual de mermas.
/// Conectado al GestorInventario de la capa de Negocio.
/// </summary>
public partial class FormInventario : Form
{
    public FormInventario()
    {
        InitializeComponent();
        AplicarTema();
        Load += (_, _) => RefrescarTodo();
    }

    private void AplicarTema()
    {
        EstiloControles.EstilizarFormulario(this);
        lblTitulo.ForeColor = ColoresDark.AcentoPrimario;
        lblSecNuevo.ForeColor = ColoresDark.TextoPrincipal;
        lblSecMerma.ForeColor = ColoresDark.Advertencia;
        EstiloControles.EstilizarGrilla(dgvIngredientes);

        foreach (var c in new[] { txtNombre, txtStock, txtUnidad, txtCosto, txtCantidadMerma, txtMotivo })
            EstiloControles.EstilizarCampo(c);

        cboIngrediente.BackColor = ColoresDark.FondoCampo;
        cboIngrediente.ForeColor = ColoresDark.TextoPrincipal;
        cboIngrediente.FlatStyle = FlatStyle.Flat;

        EstiloControles.EstilizarBotonPrimario(btnAgregar);
        EstiloControles.EstilizarBotonPrimario(btnMerma);
        btnMerma.BackColor = ColoresDark.Negativo;
    }

    private void RefrescarTodo()
    {
        using ContenedorServicios servicios = FabricaServicios.CrearContenedor();
        var ingredientes = servicios.Inventario.ListarIngredientes();

        dgvIngredientes.DataSource = ingredientes.Select(i => new
        {
            i.Id,
            i.Nombre,
            Stock = i.StockActual,
            i.UnidadMedida,
            Costo = i.CostoPorUnidad
        }).ToList();

        // Combo de mermas
        cboIngrediente.DataSource = ingredientes;
        cboIngrediente.DisplayMember = nameof(Ingrediente.Nombre);
        cboIngrediente.ValueMember = nameof(Ingrediente.Id);
        cboIngrediente.SelectedIndex = ingredientes.Count > 0 ? 0 : -1;
    }

    private void btnAgregar_Click(object? sender, EventArgs e)
    {
        if (!TryDecimal(txtStock.Text, out decimal stock))
        {
            Aviso("Stock inicial inválido.");
            return;
        }
        if (!TryDecimal(txtCosto.Text, out decimal costo))
        {
            Aviso("Costo por unidad inválido.");
            return;
        }

        try
        {
            using ContenedorServicios servicios = FabricaServicios.CrearContenedor();
            servicios.Inventario.CrearIngrediente(txtNombre.Text.Trim(), stock, txtUnidad.Text.Trim(), costo);

            LimpiarAlta();
            RefrescarTodo();
        }
        catch (Exception ex)
        {
            Aviso(ex.Message);
        }
    }

    private void btnMerma_Click(object? sender, EventArgs e)
    {
        if (cboIngrediente.SelectedValue is not int ingredienteId)
        {
            Aviso("Seleccione un ingrediente.");
            return;
        }
        if (!TryDecimal(txtCantidadMerma.Text, out decimal cantidad) || cantidad <= 0)
        {
            Aviso("Cantidad de merma inválida.");
            return;
        }

        try
        {
            using ContenedorServicios servicios = FabricaServicios.CrearContenedor();
            servicios.Inventario.RegistrarMerma(ingredienteId, cantidad, txtMotivo.Text.Trim());

            txtCantidadMerma.Clear();
            txtMotivo.Clear();
            RefrescarTodo();
            Aviso("Merma registrada y stock descontado.");
        }
        catch (Exception ex)
        {
            Aviso(ex.Message);
        }
    }

    private void LimpiarAlta()
    {
        txtNombre.Clear();
        txtStock.Clear();
        txtUnidad.Clear();
        txtCosto.Clear();
        txtNombre.Focus();
    }

    private static bool TryDecimal(string texto, out decimal valor)
    {
        return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out valor)
            || decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out valor);
    }

    private void Aviso(string mensaje) =>
        MessageBox.Show(mensaje, "Inventario", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
