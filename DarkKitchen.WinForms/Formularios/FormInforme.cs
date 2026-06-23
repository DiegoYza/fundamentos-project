using System;
using System.Windows.Forms;
using DarkKitchen.Negocio.DTOs;
using DarkKitchen.Negocio.Enums;
using DarkKitchen.Negocio.Infraestructura;
using DarkKitchen.WinForms.Tema;

namespace DarkKitchen.WinForms.Formularios;

/// <summary>
/// Muestra el desglose del Informe de Rentabilidad para un rango de tiempo,
/// calculado por el AnalistaFinanciero.
/// </summary>
public partial class FormInforme : Form
{
    private readonly RangoTiempo _rango;

    public FormInforme(RangoTiempo rango)
    {
        _rango = rango;
        InitializeComponent();
        AplicarTema();
        Load += (_, _) => CargarInforme();
    }

    private void AplicarTema()
    {
        EstiloControles.EstilizarFormulario(this);
        lblTitulo.ForeColor = ColoresDark.AcentoPrimario;
        lblRango.ForeColor = ColoresDark.TextoSecundario;
        lblMetricas.ForeColor = ColoresDark.TextoSecundario;
        EstiloControles.EstilizarTarjeta(panelDetalle);
        EstiloControles.EstilizarBotonSecundario(btnCerrar);
    }

    private void CargarInforme()
    {
        using ContenedorServicios servicios = FabricaServicios.CrearContenedor();
        ResultadoRentabilidad r = servicios.Finanzas.GenerarInforme(_rango);

        lblRango.Text = $"Rango: {NombreRango(_rango)}  ({r.FechaInicio:dd/MM/yyyy} – {r.FechaFin:dd/MM/yyyy})";

        lblvIngresos.Text = FormatadorMoneda.FormatearSoles(r.IngresosVentas);
        lblvInsumos.Text = FormatadorMoneda.FormatearSoles(r.CostoInsumos);
        lblvMermas.Text = FormatadorMoneda.FormatearSoles(r.CostoMermas);
        lblvGastos.Text = FormatadorMoneda.FormatearSoles(r.GastosOperativos);
        lblvDelivery.Text = FormatadorMoneda.FormatearSoles(r.BalanceDelivery);

        lblvIngresos.ForeColor = ColoresDark.Positivo;
        lblvInsumos.ForeColor = ColoresDark.Negativo;
        lblvMermas.ForeColor = ColoresDark.Negativo;
        lblvGastos.ForeColor = ColoresDark.Negativo;
        lblvDelivery.ForeColor = r.BalanceDelivery >= 0 ? ColoresDark.Positivo : ColoresDark.Negativo;

        lblvRent.Text = FormatadorMoneda.FormatearSoles(r.RentabilidadNeta);
        lblvRent.ForeColor = r.RentabilidadNeta >= 0 ? ColoresDark.Positivo : ColoresDark.Negativo;

        lblMetricas.Text =
            $"Margen bruto: {FormatadorMoneda.FormatearSoles(r.MargenBruto)}   |   Margen %: {r.MargenPorcentaje:0.0}%   |   " +
            $"Pedidos: {r.CantidadPedidos}   |   Ticket promedio: {FormatadorMoneda.FormatearSoles(r.TicketPromedio)}";
    }

    private static string NombreRango(RangoTiempo rango) => rango switch
    {
        RangoTiempo.Hoy => "HOY",
        RangoTiempo.EstaSemana => "ESTA SEMANA",
        RangoTiempo.EsteMes => "ESTE MES",
        _ => rango.ToString()
    };

    private void btnCerrar_Click(object? sender, EventArgs e) => Close();
}
