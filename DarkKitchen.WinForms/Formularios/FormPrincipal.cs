using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DarkKitchen.Datos.Entidades;
using DarkKitchen.Negocio.DTOs;
using DarkKitchen.Negocio.Enums;
using DarkKitchen.Negocio.Infraestructura;
using DarkKitchen.WinForms.Tema;

namespace DarkKitchen.WinForms.Formularios;

/// <summary>
/// Panel principal (Dashboard). Muestra KPIs financieros, alertas de stock crítico
/// (en rojo/naranja) y el botón estrella de Informe de Rentabilidad. Punto de
/// navegación hacia el resto de los módulos.
/// </summary>
public partial class FormPrincipal : Form
{
    private readonly Usuario _usuario;

    public FormPrincipal(Usuario usuario)
    {
        _usuario = usuario;
        InitializeComponent();
        AplicarTema();
        lblUsuario.Text = $"Usuario: {_usuario.NombreUsuario} ({_usuario.Rol})";
        Load += (_, _) => RefrescarDashboard();
    }

    private void AplicarTema()
    {
        EstiloControles.EstilizarFormulario(this);
        panelTop.BackColor = ColoresDark.FondoPanel;
        panelNav.BackColor = ColoresDark.FondoPanel;
        lblApp.ForeColor = ColoresDark.AcentoPrimario;
        EstiloControles.EstilizarBotonSecundario(btnSalir);

        foreach (Button b in new[] { btnPedidos, btnInventario, btnProductos, btnGastos })
            EstiloControles.EstilizarBotonSecundario(b);

        EstiloControles.EstilizarTarjeta(panelRango);
        EstiloControles.EstilizarBotonPrimario(btnInforme);

        foreach (Panel card in new[] { cardVentas, cardPedidos, cardRent })
            EstiloControles.EstilizarTarjeta(card);

        lblVentasTit.ForeColor = ColoresDark.TextoSecundario;
        lblPedidosTit.ForeColor = ColoresDark.TextoSecundario;
        lblRentTit.ForeColor = ColoresDark.TextoSecundario;
        lblVentasVal.ForeColor = ColoresDark.TextoPrincipal;
        lblPedidosVal.ForeColor = ColoresDark.TextoPrincipal;
        lblAlertasTit.ForeColor = ColoresDark.Advertencia;

        EstiloControles.EstilizarGrilla(dgvAlertas);
    }

    /// <summary>Devuelve el rango de tiempo seleccionado en los radios.</summary>
    private RangoTiempo RangoSeleccionado()
    {
        if (rdoSemana.Checked) return RangoTiempo.EstaSemana;
        if (rdoMes.Checked) return RangoTiempo.EsteMes;
        return RangoTiempo.Hoy;
    }

    /// <summary>Recarga KPIs financieros y alertas de stock desde la capa de Negocio.</summary>
    private void RefrescarDashboard()
    {
        using ContenedorServicios servicios = FabricaServicios.CrearContenedor();

        RangoTiempo rango = RangoSeleccionado();
        KpiDashboard kpis = servicios.Finanzas.ObtenerKpis(rango);

        lblVentasVal.Text = FormatadorMoneda.FormatearSolesSinDecimales(kpis.Ventas);
        lblPedidosVal.Text = kpis.CantidadPedidos.ToString();
        lblRentVal.Text = FormatadorMoneda.FormatearSolesSinDecimales(kpis.RentabilidadNeta);
        lblRentVal.ForeColor = kpis.RentabilidadNeta >= 0 ? ColoresDark.Positivo : ColoresDark.Negativo;

        decimal umbral = numUmbral.Value;
        List<AlertaStock> alertas = servicios.Inventario.ObtenerAlertasStock(umbral);
        dgvAlertas.DataSource = alertas.Select(a => new
        {
            Ingrediente = a.Nombre,
            Stock = a.StockActual,
            Unidad = a.UnidadMedida,
            Umbral = a.UmbralCritico
        }).ToList();

        ColorearAlertas(alertas, umbral);
    }

    /// <summary>Pinta en rojo el stock en 0 o muy bajo y en naranja el resto de alertas.</summary>
    private void ColorearAlertas(List<AlertaStock> alertas, decimal umbral)
    {
        for (int i = 0; i < dgvAlertas.Rows.Count && i < alertas.Count; i++)
        {
            decimal stock = alertas[i].StockActual;
            Color color = stock <= umbral / 2 ? ColoresDark.Negativo : ColoresDark.Advertencia;
            dgvAlertas.Rows[i].DefaultCellStyle.ForeColor = color;
            dgvAlertas.Rows[i].DefaultCellStyle.SelectionForeColor = color;
        }
    }

    private void btnInforme_Click(object? sender, EventArgs e)
    {
        using var informe = new FormInforme(RangoSeleccionado());
        informe.ShowDialog(this);
    }

    private void Rango_CheckedChanged(object? sender, EventArgs e)
    {
        if (sender is RadioButton { Checked: true })
            RefrescarDashboard();
    }

    private void numUmbral_ValueChanged(object? sender, EventArgs e) => RefrescarDashboard();

    private void btnPedidos_Click(object? sender, EventArgs e) => AbrirModulo(new FormPedidos());
    private void btnInventario_Click(object? sender, EventArgs e) => AbrirModulo(new FormInventario());
    private void btnProductos_Click(object? sender, EventArgs e) => AbrirModulo(new FormProductos());
    private void btnGastos_Click(object? sender, EventArgs e) => AbrirModulo(new FormGastos());

    private void AbrirModulo(Form modulo)
    {
        using (modulo)
            modulo.ShowDialog(this);
        RefrescarDashboard(); // reflejar cambios al volver
    }

    private void btnSalir_Click(object? sender, EventArgs e) => Close();
}
