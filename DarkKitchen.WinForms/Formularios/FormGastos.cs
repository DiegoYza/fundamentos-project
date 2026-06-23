using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DarkKitchen.Negocio.Infraestructura;
using DarkKitchen.WinForms.Tema;

namespace DarkKitchen.WinForms.Formularios;

/// <summary>
/// Registro y consulta de gastos operativos. Conectado al AnalistaFinanciero,
/// que los resta en el Informe de Rentabilidad.
/// </summary>
public partial class FormGastos : Form
{
    public FormGastos()
    {
        InitializeComponent();
        AplicarTema();
        Load += (_, _) => RefrescarTodo();
    }

    private void AplicarTema()
    {
        EstiloControles.EstilizarFormulario(this);
        lblTitulo.ForeColor = ColoresDark.AcentoPrimario;
        EstiloControles.EstilizarCampo(txtDescripcion);
        EstiloControles.EstilizarCampo(txtMonto);
        EstiloControles.EstilizarBotonPrimario(btnAgregar);
        EstiloControles.EstilizarGrilla(dgvGastos);
    }

    private void RefrescarTodo()
    {
        using ContenedorServicios servicios = FabricaServicios.CrearContenedor();
        var gastos = servicios.Finanzas.ListarGastos();
        dgvGastos.DataSource = gastos.Select(g => new
        {
            g.Descripcion,
            g.Monto,
            Fecha = g.FechaGasto.ToString("dd/MM/yyyy")
        }).ToList();
    }

    private void btnAgregar_Click(object? sender, EventArgs e)
    {
        if (!TryDecimal(txtMonto.Text, out decimal monto) || monto <= 0)
        {
            Aviso("Monto inválido.");
            return;
        }

        try
        {
            using ContenedorServicios servicios = FabricaServicios.CrearContenedor();
            servicios.Finanzas.RegistrarGasto(txtDescripcion.Text.Trim(), monto, dtpFecha.Value);

            txtDescripcion.Clear();
            txtMonto.Clear();
            RefrescarTodo();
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
        MessageBox.Show(mensaje, "Gastos", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
