using System.Drawing;
using System.Windows.Forms;

namespace DarkKitchen.WinForms.Formularios;

partial class FormPrincipal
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
        this.panelTop = new Panel();
        this.lblApp = new Label();
        this.lblUsuario = new Label();
        this.btnSalir = new Button();
        this.panelNav = new Panel();
        this.btnPedidos = new Button();
        this.btnInventario = new Button();
        this.btnProductos = new Button();
        this.btnGastos = new Button();
        this.panelRango = new Panel();
        this.lblRango = new Label();
        this.rdoHoy = new RadioButton();
        this.rdoSemana = new RadioButton();
        this.rdoMes = new RadioButton();
        this.lblUmbral = new Label();
        this.numUmbral = new NumericUpDown();
        this.btnInforme = new Button();
        this.cardVentas = new Panel();
        this.lblVentasTit = new Label();
        this.lblVentasVal = new Label();
        this.cardPedidos = new Panel();
        this.lblPedidosTit = new Label();
        this.lblPedidosVal = new Label();
        this.cardRent = new Panel();
        this.lblRentTit = new Label();
        this.lblRentVal = new Label();
        this.lblAlertasTit = new Label();
        this.dgvAlertas = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)this.numUmbral).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.dgvAlertas).BeginInit();
        this.SuspendLayout();

        // panelTop
        this.panelTop.Dock = DockStyle.Top;
        this.panelTop.Height = 60;
        this.panelTop.Controls.Add(this.lblApp);
        this.panelTop.Controls.Add(this.lblUsuario);
        this.panelTop.Controls.Add(this.btnSalir);

        // lblApp
        this.lblApp.Text = "DARK KITCHEN ERP";
        this.lblApp.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
        this.lblApp.Location = new Point(20, 14);
        this.lblApp.Size = new Size(300, 32);

        // lblUsuario
        this.lblUsuario.Text = "Usuario:";
        this.lblUsuario.TextAlign = ContentAlignment.MiddleRight;
        this.lblUsuario.Location = new Point(620, 18);
        this.lblUsuario.Size = new Size(280, 24);
        this.lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        // btnSalir
        this.btnSalir.Text = "Salir";
        this.btnSalir.Location = new Point(910, 14);
        this.btnSalir.Size = new Size(70, 32);
        this.btnSalir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnSalir.Click += this.btnSalir_Click;

        // panelNav
        this.panelNav.Dock = DockStyle.Left;
        this.panelNav.Width = 190;
        this.panelNav.Controls.Add(this.btnPedidos);
        this.panelNav.Controls.Add(this.btnInventario);
        this.panelNav.Controls.Add(this.btnProductos);
        this.panelNav.Controls.Add(this.btnGastos);

        // btnPedidos
        this.btnPedidos.Text = "🛵  Tomar Pedido";
        this.btnPedidos.Location = new Point(15, 30);
        this.btnPedidos.Size = new Size(160, 45);
        this.btnPedidos.TextAlign = ContentAlignment.MiddleLeft;
        this.btnPedidos.Click += this.btnPedidos_Click;

        // btnInventario
        this.btnInventario.Text = "📦  Inventario / Mermas";
        this.btnInventario.Location = new Point(15, 85);
        this.btnInventario.Size = new Size(160, 45);
        this.btnInventario.TextAlign = ContentAlignment.MiddleLeft;
        this.btnInventario.Click += this.btnInventario_Click;

        // btnProductos
        this.btnProductos.Text = "🍔  Productos / Recetas";
        this.btnProductos.Location = new Point(15, 140);
        this.btnProductos.Size = new Size(160, 45);
        this.btnProductos.TextAlign = ContentAlignment.MiddleLeft;
        this.btnProductos.Click += this.btnProductos_Click;

        // btnGastos
        this.btnGastos.Text = "💸  Gastos Operativos";
        this.btnGastos.Location = new Point(15, 195);
        this.btnGastos.Size = new Size(160, 45);
        this.btnGastos.TextAlign = ContentAlignment.MiddleLeft;
        this.btnGastos.Click += this.btnGastos_Click;

        // panelRango
        this.panelRango.Location = new Point(210, 80);
        this.panelRango.Size = new Size(770, 60);
        this.panelRango.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.panelRango.Controls.Add(this.lblRango);
        this.panelRango.Controls.Add(this.rdoHoy);
        this.panelRango.Controls.Add(this.rdoSemana);
        this.panelRango.Controls.Add(this.rdoMes);
        this.panelRango.Controls.Add(this.lblUmbral);
        this.panelRango.Controls.Add(this.numUmbral);

        // lblRango
        this.lblRango.Text = "Rango:";
        this.lblRango.Location = new Point(15, 20);
        this.lblRango.Size = new Size(55, 22);

        // rdoHoy
        this.rdoHoy.Text = "Hoy";
        this.rdoHoy.Location = new Point(75, 18);
        this.rdoHoy.Size = new Size(70, 26);
        this.rdoHoy.Checked = true;
        this.rdoHoy.CheckedChanged += this.Rango_CheckedChanged;

        // rdoSemana
        this.rdoSemana.Text = "Esta Semana";
        this.rdoSemana.Location = new Point(150, 18);
        this.rdoSemana.Size = new Size(120, 26);
        this.rdoSemana.CheckedChanged += this.Rango_CheckedChanged;

        // rdoMes
        this.rdoMes.Text = "Este Mes";
        this.rdoMes.Location = new Point(275, 18);
        this.rdoMes.Size = new Size(100, 26);
        this.rdoMes.CheckedChanged += this.Rango_CheckedChanged;

        // lblUmbral
        this.lblUmbral.Text = "Umbral stock crítico:";
        this.lblUmbral.Location = new Point(420, 20);
        this.lblUmbral.Size = new Size(150, 22);

        // numUmbral
        this.numUmbral.Location = new Point(575, 18);
        this.numUmbral.Size = new Size(70, 27);
        this.numUmbral.DecimalPlaces = 1;
        this.numUmbral.Maximum = 100000;
        this.numUmbral.Value = 5;
        this.numUmbral.ValueChanged += this.numUmbral_ValueChanged;

        // btnInforme
        this.btnInforme.Text = "📊  GENERAR INFORME DE RENTABILIDAD";
        this.btnInforme.Location = new Point(210, 150);
        this.btnInforme.Size = new Size(770, 60);
        this.btnInforme.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.btnInforme.Font = new Font("Segoe UI Semibold", 13f, FontStyle.Bold);
        this.btnInforme.Click += this.btnInforme_Click;

        // cardVentas
        this.cardVentas.Location = new Point(210, 230);
        this.cardVentas.Size = new Size(245, 90);
        this.cardVentas.Controls.Add(this.lblVentasTit);
        this.cardVentas.Controls.Add(this.lblVentasVal);

        // lblVentasTit
        this.lblVentasTit.Text = "VENTAS";
        this.lblVentasTit.Location = new Point(15, 12);
        this.lblVentasTit.Size = new Size(200, 20);

        // lblVentasVal
        this.lblVentasVal.Text = "$0";
        this.lblVentasVal.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
        this.lblVentasVal.Location = new Point(15, 38);
        this.lblVentasVal.Size = new Size(220, 40);

        // cardPedidos
        this.cardPedidos.Location = new Point(472, 230);
        this.cardPedidos.Size = new Size(245, 90);
        this.cardPedidos.Controls.Add(this.lblPedidosTit);
        this.cardPedidos.Controls.Add(this.lblPedidosVal);

        // lblPedidosTit
        this.lblPedidosTit.Text = "PEDIDOS";
        this.lblPedidosTit.Location = new Point(15, 12);
        this.lblPedidosTit.Size = new Size(200, 20);

        // lblPedidosVal
        this.lblPedidosVal.Text = "0";
        this.lblPedidosVal.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
        this.lblPedidosVal.Location = new Point(15, 38);
        this.lblPedidosVal.Size = new Size(220, 40);

        // cardRent
        this.cardRent.Location = new Point(734, 230);
        this.cardRent.Size = new Size(246, 90);
        this.cardRent.Controls.Add(this.lblRentTit);
        this.cardRent.Controls.Add(this.lblRentVal);

        // lblRentTit
        this.lblRentTit.Text = "RENTABILIDAD";
        this.lblRentTit.Location = new Point(15, 12);
        this.lblRentTit.Size = new Size(200, 20);

        // lblRentVal
        this.lblRentVal.Text = "$0";
        this.lblRentVal.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
        this.lblRentVal.Location = new Point(15, 38);
        this.lblRentVal.Size = new Size(220, 40);

        // lblAlertasTit
        this.lblAlertasTit.Text = "⚠ ALERTAS DE STOCK CRÍTICO";
        this.lblAlertasTit.Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold);
        this.lblAlertasTit.Location = new Point(210, 335);
        this.lblAlertasTit.Size = new Size(400, 25);

        // dgvAlertas
        this.dgvAlertas.Location = new Point(210, 365);
        this.dgvAlertas.Size = new Size(770, 200);
        this.dgvAlertas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        // FormPrincipal
        this.ClientSize = new Size(1000, 600);
        this.Controls.Add(this.dgvAlertas);
        this.Controls.Add(this.lblAlertasTit);
        this.Controls.Add(this.cardVentas);
        this.Controls.Add(this.cardPedidos);
        this.Controls.Add(this.cardRent);
        this.Controls.Add(this.btnInforme);
        this.Controls.Add(this.panelRango);
        this.Controls.Add(this.panelNav);
        this.Controls.Add(this.panelTop);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Dark Kitchen — Panel Principal";
        this.MinimumSize = new Size(1016, 639);
        ((System.ComponentModel.ISupportInitialize)this.numUmbral).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.dgvAlertas).EndInit();
        this.ResumeLayout(false);
    }

    private Panel panelTop;
    private Label lblApp;
    private Label lblUsuario;
    private Button btnSalir;
    private Panel panelNav;
    private Button btnPedidos;
    private Button btnInventario;
    private Button btnProductos;
    private Button btnGastos;
    private Panel panelRango;
    private Label lblRango;
    private RadioButton rdoHoy;
    private RadioButton rdoSemana;
    private RadioButton rdoMes;
    private Label lblUmbral;
    private NumericUpDown numUmbral;
    private Button btnInforme;
    private Panel cardVentas;
    private Label lblVentasTit;
    private Label lblVentasVal;
    private Panel cardPedidos;
    private Label lblPedidosTit;
    private Label lblPedidosVal;
    private Panel cardRent;
    private Label lblRentTit;
    private Label lblRentVal;
    private Label lblAlertasTit;
    private DataGridView dgvAlertas;
}
