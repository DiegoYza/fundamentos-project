using System.Drawing;
using System.Windows.Forms;

namespace DarkKitchen.WinForms.Formularios;

partial class FormPedidos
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
        this.lblTel = new Label();
        this.txtTelefono = new TextBox();
        this.btnBuscar = new Button();
        this.lblNombre = new Label();
        this.txtNombre = new TextBox();
        this.lblDireccion = new Label();
        this.txtDireccion = new TextBox();
        this.lblSecProd = new Label();
        this.lblProducto = new Label();
        this.cboProducto = new ComboBox();
        this.lblCant = new Label();
        this.numCantidad = new NumericUpDown();
        this.btnAgregarLinea = new Button();
        this.btnQuitarLinea = new Button();
        this.dgvDetalle = new DataGridView();
        this.lblSecDelivery = new Label();
        this.lblCobrado = new Label();
        this.txtCobrado = new TextBox();
        this.lblPagado = new Label();
        this.txtPagado = new TextBox();
        this.lblTotal = new Label();
        this.btnConfirmar = new Button();
        this.btnCancelar = new Button();
        ((System.ComponentModel.ISupportInitialize)this.numCantidad).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.dgvDetalle).BeginInit();
        this.SuspendLayout();

        // lblTitulo
        this.lblTitulo.Text = "NUEVO PEDIDO (WhatsApp)";
        this.lblTitulo.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
        this.lblTitulo.Location = new Point(20, 15);
        this.lblTitulo.Size = new Size(500, 32);

        // lblTel
        this.lblTel.Text = "Teléfono";
        this.lblTel.Location = new Point(20, 58);
        this.lblTel.Size = new Size(120, 20);
        // txtTelefono
        this.txtTelefono.Location = new Point(20, 80);
        this.txtTelefono.Size = new Size(180, 27);
        // btnBuscar
        this.btnBuscar.Text = "🔍 Buscar";
        this.btnBuscar.Location = new Point(208, 79);
        this.btnBuscar.Size = new Size(90, 29);
        this.btnBuscar.Click += this.btnBuscar_Click;

        // lblNombre
        this.lblNombre.Text = "Nombre";
        this.lblNombre.Location = new Point(320, 58);
        this.lblNombre.Size = new Size(120, 20);
        // txtNombre
        this.txtNombre.Location = new Point(320, 80);
        this.txtNombre.Size = new Size(240, 27);

        // lblDireccion
        this.lblDireccion.Text = "Dirección";
        this.lblDireccion.Location = new Point(580, 58);
        this.lblDireccion.Size = new Size(120, 20);
        // txtDireccion
        this.txtDireccion.Location = new Point(580, 80);
        this.txtDireccion.Size = new Size(290, 27);

        // lblSecProd
        this.lblSecProd.Text = "Productos";
        this.lblSecProd.Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold);
        this.lblSecProd.Location = new Point(20, 125);
        this.lblSecProd.Size = new Size(200, 24);

        // lblProducto
        this.lblProducto.Text = "Producto";
        this.lblProducto.Location = new Point(20, 152);
        this.lblProducto.Size = new Size(120, 20);
        // cboProducto
        this.cboProducto.Location = new Point(20, 174);
        this.cboProducto.Size = new Size(250, 28);
        this.cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;

        // lblCant
        this.lblCant.Text = "Cantidad";
        this.lblCant.Location = new Point(290, 152);
        this.lblCant.Size = new Size(80, 20);
        // numCantidad
        this.numCantidad.Location = new Point(290, 174);
        this.numCantidad.Size = new Size(80, 27);
        this.numCantidad.Minimum = 1;
        this.numCantidad.Maximum = 1000;
        this.numCantidad.Value = 1;

        // btnAgregarLinea
        this.btnAgregarLinea.Text = "+ Agregar";
        this.btnAgregarLinea.Location = new Point(390, 173);
        this.btnAgregarLinea.Size = new Size(120, 29);
        this.btnAgregarLinea.Click += this.btnAgregarLinea_Click;

        // btnQuitarLinea
        this.btnQuitarLinea.Text = "− Quitar";
        this.btnQuitarLinea.Location = new Point(520, 173);
        this.btnQuitarLinea.Size = new Size(120, 29);
        this.btnQuitarLinea.Click += this.btnQuitarLinea_Click;

        // dgvDetalle
        this.dgvDetalle.Location = new Point(20, 215);
        this.dgvDetalle.Size = new Size(850, 190);

        // lblSecDelivery
        this.lblSecDelivery.Text = "Delivery";
        this.lblSecDelivery.Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold);
        this.lblSecDelivery.Location = new Point(20, 420);
        this.lblSecDelivery.Size = new Size(200, 24);

        // lblCobrado
        this.lblCobrado.Text = "Costo delivery cobrado";
        this.lblCobrado.Location = new Point(20, 448);
        this.lblCobrado.Size = new Size(160, 20);
        // txtCobrado
        this.txtCobrado.Location = new Point(20, 470);
        this.txtCobrado.Size = new Size(150, 27);
        this.txtCobrado.Text = "0";

        // lblPagado
        this.lblPagado.Text = "Pago al motorizado";
        this.lblPagado.Location = new Point(190, 448);
        this.lblPagado.Size = new Size(160, 20);
        // txtPagado
        this.txtPagado.Location = new Point(190, 470);
        this.txtPagado.Size = new Size(150, 27);
        this.txtPagado.Text = "0";

        // lblTotal
        this.lblTotal.Text = "TOTAL: $0";
        this.lblTotal.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
        this.lblTotal.TextAlign = ContentAlignment.MiddleRight;
        this.lblTotal.Location = new Point(540, 455);
        this.lblTotal.Size = new Size(330, 45);

        // btnConfirmar
        this.btnConfirmar.Text = "CONFIRMAR PEDIDO";
        this.btnConfirmar.Location = new Point(20, 520);
        this.btnConfirmar.Size = new Size(280, 48);
        this.btnConfirmar.Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold);
        this.btnConfirmar.Click += this.btnConfirmar_Click;

        // btnCancelar
        this.btnCancelar.Text = "Cancelar";
        this.btnCancelar.Location = new Point(320, 520);
        this.btnCancelar.Size = new Size(130, 48);
        this.btnCancelar.Click += this.btnCancelar_Click;

        // FormPedidos
        this.ClientSize = new Size(895, 590);
        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.lblTel);
        this.Controls.Add(this.txtTelefono);
        this.Controls.Add(this.btnBuscar);
        this.Controls.Add(this.lblNombre);
        this.Controls.Add(this.txtNombre);
        this.Controls.Add(this.lblDireccion);
        this.Controls.Add(this.txtDireccion);
        this.Controls.Add(this.lblSecProd);
        this.Controls.Add(this.lblProducto);
        this.Controls.Add(this.cboProducto);
        this.Controls.Add(this.lblCant);
        this.Controls.Add(this.numCantidad);
        this.Controls.Add(this.btnAgregarLinea);
        this.Controls.Add(this.btnQuitarLinea);
        this.Controls.Add(this.dgvDetalle);
        this.Controls.Add(this.lblSecDelivery);
        this.Controls.Add(this.lblCobrado);
        this.Controls.Add(this.txtCobrado);
        this.Controls.Add(this.lblPagado);
        this.Controls.Add(this.txtPagado);
        this.Controls.Add(this.lblTotal);
        this.Controls.Add(this.btnConfirmar);
        this.Controls.Add(this.btnCancelar);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Dark Kitchen — Toma de Pedidos";
        ((System.ComponentModel.ISupportInitialize)this.numCantidad).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.dgvDetalle).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label lblTitulo;
    private Label lblTel;
    private TextBox txtTelefono;
    private Button btnBuscar;
    private Label lblNombre;
    private TextBox txtNombre;
    private Label lblDireccion;
    private TextBox txtDireccion;
    private Label lblSecProd;
    private Label lblProducto;
    private ComboBox cboProducto;
    private Label lblCant;
    private NumericUpDown numCantidad;
    private Button btnAgregarLinea;
    private Button btnQuitarLinea;
    private DataGridView dgvDetalle;
    private Label lblSecDelivery;
    private Label lblCobrado;
    private TextBox txtCobrado;
    private Label lblPagado;
    private TextBox txtPagado;
    private Label lblTotal;
    private Button btnConfirmar;
    private Button btnCancelar;
}
