using System.Drawing;
using System.Windows.Forms;

namespace DarkKitchen.WinForms.Formularios;

partial class FormInforme
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblTitulo = new Label();
        this.lblRango = new Label();
        this.panelDetalle = new Panel();
        this.lblcIngresos = new Label();
        this.lblvIngresos = new Label();
        this.lblcInsumos = new Label();
        this.lblvInsumos = new Label();
        this.lblcMermas = new Label();
        this.lblvMermas = new Label();
        this.lblcGastos = new Label();
        this.lblvGastos = new Label();
        this.lblcDelivery = new Label();
        this.lblvDelivery = new Label();
        this.lblcRent = new Label();
        this.lblvRent = new Label();
        this.lblMetricas = new Label();
        this.btnCerrar = new Button();
        this.panelDetalle.SuspendLayout();
        this.SuspendLayout();

        // lblTitulo
        this.lblTitulo.Text = "INFORME DE RENTABILIDAD";
        this.lblTitulo.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
        this.lblTitulo.Location = new Point(20, 18);
        this.lblTitulo.Size = new Size(500, 32);

        // lblRango
        this.lblRango.Text = "Rango:";
        this.lblRango.Font = new Font("Segoe UI", 10f);
        this.lblRango.Location = new Point(22, 52);
        this.lblRango.Size = new Size(500, 22);

        // panelDetalle
        this.panelDetalle.Location = new Point(20, 85);
        this.panelDetalle.Size = new Size(500, 290);
        this.panelDetalle.Controls.Add(this.lblcIngresos);
        this.panelDetalle.Controls.Add(this.lblvIngresos);
        this.panelDetalle.Controls.Add(this.lblcInsumos);
        this.panelDetalle.Controls.Add(this.lblvInsumos);
        this.panelDetalle.Controls.Add(this.lblcMermas);
        this.panelDetalle.Controls.Add(this.lblvMermas);
        this.panelDetalle.Controls.Add(this.lblcGastos);
        this.panelDetalle.Controls.Add(this.lblvGastos);
        this.panelDetalle.Controls.Add(this.lblcDelivery);
        this.panelDetalle.Controls.Add(this.lblvDelivery);
        this.panelDetalle.Controls.Add(this.lblcRent);
        this.panelDetalle.Controls.Add(this.lblvRent);

        ConfigurarFila(this.lblcIngresos, this.lblvIngresos, "(+) Ingresos por Ventas", 20);
        ConfigurarFila(this.lblcInsumos, this.lblvInsumos, "(−) Costo de Insumos (CMV)", 55);
        ConfigurarFila(this.lblcMermas, this.lblvMermas, "(−) Costo de Mermas", 90);
        ConfigurarFila(this.lblcGastos, this.lblvGastos, "(−) Gastos Operativos", 125);
        ConfigurarFila(this.lblcDelivery, this.lblvDelivery, "(±) Balance de Delivery", 160);

        // lblcRent
        this.lblcRent.Text = "═══  RENTABILIDAD NETA  ═══";
        this.lblcRent.Font = new Font("Segoe UI Semibold", 12f, FontStyle.Bold);
        this.lblcRent.Location = new Point(20, 215);
        this.lblcRent.Size = new Size(300, 30);
        // lblvRent
        this.lblvRent.Text = "$0";
        this.lblvRent.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
        this.lblvRent.TextAlign = ContentAlignment.MiddleRight;
        this.lblvRent.Location = new Point(320, 210);
        this.lblvRent.Size = new Size(160, 40);

        // lblMetricas
        this.lblMetricas.Text = "Margen bruto: -   |   Margen %: -   |   Pedidos: -   |   Ticket promedio: -";
        this.lblMetricas.Location = new Point(22, 385);
        this.lblMetricas.Size = new Size(500, 25);

        // btnCerrar
        this.btnCerrar.Text = "Cerrar";
        this.btnCerrar.Location = new Point(400, 420);
        this.btnCerrar.Size = new Size(120, 40);
        this.btnCerrar.Click += this.btnCerrar_Click;

        // FormInforme
        this.ClientSize = new Size(545, 480);
        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.lblRango);
        this.Controls.Add(this.panelDetalle);
        this.Controls.Add(this.lblMetricas);
        this.Controls.Add(this.btnCerrar);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Dark Kitchen — Informe de Rentabilidad";
        this.panelDetalle.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    /// <summary>Configura una fila concepto (izquierda) + valor (derecha) del informe.</summary>
    private static void ConfigurarFila(Label concepto, Label valor, string texto, int y)
    {
        concepto.Text = texto;
        concepto.Font = new Font("Segoe UI", 11f);
        concepto.Location = new Point(20, y);
        concepto.Size = new Size(290, 26);

        valor.Text = "$0";
        valor.Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold);
        valor.TextAlign = ContentAlignment.MiddleRight;
        valor.Location = new Point(310, y);
        valor.Size = new Size(170, 26);
    }

    private Label lblTitulo;
    private Label lblRango;
    private Panel panelDetalle;
    private Label lblcIngresos;
    private Label lblvIngresos;
    private Label lblcInsumos;
    private Label lblvInsumos;
    private Label lblcMermas;
    private Label lblvMermas;
    private Label lblcGastos;
    private Label lblvGastos;
    private Label lblcDelivery;
    private Label lblvDelivery;
    private Label lblcRent;
    private Label lblvRent;
    private Label lblMetricas;
    private Button btnCerrar;
}
