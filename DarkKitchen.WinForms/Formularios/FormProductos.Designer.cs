using System.Drawing;
using System.Windows.Forms;

namespace DarkKitchen.WinForms.Formularios;

partial class FormProductos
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
        this.dgvProductos = new DataGridView();
        this.lblSecNuevo = new Label();
        this.lblNombre = new Label();
        this.txtNombre = new TextBox();
        this.lblPrecio = new Label();
        this.txtPrecio = new TextBox();
        this.chkActivo = new CheckBox();
        this.btnAgregarProd = new Button();
        this.lblSecReceta = new Label();
        this.lblProd = new Label();
        this.cboProducto = new ComboBox();
        this.lblIng = new Label();
        this.cboIngrediente = new ComboBox();
        this.lblCant = new Label();
        this.txtCantidad = new TextBox();
        this.btnAgregarReceta = new Button();
        this.dgvRecetas = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)this.dgvProductos).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.dgvRecetas).BeginInit();
        this.SuspendLayout();

        // lblTitulo
        this.lblTitulo.Text = "PRODUCTOS Y RECETAS";
        this.lblTitulo.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
        this.lblTitulo.Location = new Point(20, 15);
        this.lblTitulo.Size = new Size(500, 32);

        // dgvProductos
        this.dgvProductos.Location = new Point(20, 55);
        this.dgvProductos.Size = new Size(870, 160);

        // lblSecNuevo
        this.lblSecNuevo.Text = "Nuevo producto";
        this.lblSecNuevo.Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold);
        this.lblSecNuevo.Location = new Point(20, 228);
        this.lblSecNuevo.Size = new Size(300, 24);

        // lblNombre
        this.lblNombre.Text = "Nombre";
        this.lblNombre.Location = new Point(20, 256);
        this.lblNombre.Size = new Size(120, 20);
        // txtNombre
        this.txtNombre.Location = new Point(20, 278);
        this.txtNombre.Size = new Size(280, 27);

        // lblPrecio
        this.lblPrecio.Text = "Precio";
        this.lblPrecio.Location = new Point(320, 256);
        this.lblPrecio.Size = new Size(120, 20);
        // txtPrecio
        this.txtPrecio.Location = new Point(320, 278);
        this.txtPrecio.Size = new Size(120, 27);

        // chkActivo
        this.chkActivo.Text = "Activo";
        this.chkActivo.Checked = true;
        this.chkActivo.Location = new Point(460, 280);
        this.chkActivo.Size = new Size(90, 24);

        // btnAgregarProd
        this.btnAgregarProd.Text = "+ Agregar producto";
        this.btnAgregarProd.Location = new Point(560, 277);
        this.btnAgregarProd.Size = new Size(180, 30);
        this.btnAgregarProd.Click += this.btnAgregarProd_Click;

        // lblSecReceta
        this.lblSecReceta.Text = "Receta del producto seleccionado";
        this.lblSecReceta.Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold);
        this.lblSecReceta.Location = new Point(20, 330);
        this.lblSecReceta.Size = new Size(400, 24);

        // lblProd
        this.lblProd.Text = "Producto";
        this.lblProd.Location = new Point(20, 358);
        this.lblProd.Size = new Size(180, 20);
        // cboProducto
        this.cboProducto.Location = new Point(20, 380);
        this.cboProducto.Size = new Size(220, 28);
        this.cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboProducto.SelectedIndexChanged += this.cboProducto_SelectedIndexChanged;

        // lblIng
        this.lblIng.Text = "Ingrediente";
        this.lblIng.Location = new Point(260, 358);
        this.lblIng.Size = new Size(180, 20);
        // cboIngrediente
        this.cboIngrediente.Location = new Point(260, 380);
        this.cboIngrediente.Size = new Size(220, 28);
        this.cboIngrediente.DropDownStyle = ComboBoxStyle.DropDownList;

        // lblCant
        this.lblCant.Text = "Cantidad requerida";
        this.lblCant.Location = new Point(500, 358);
        this.lblCant.Size = new Size(150, 20);
        // txtCantidad
        this.txtCantidad.Location = new Point(500, 380);
        this.txtCantidad.Size = new Size(120, 27);

        // btnAgregarReceta
        this.btnAgregarReceta.Text = "+ Agregar a receta";
        this.btnAgregarReceta.Location = new Point(640, 379);
        this.btnAgregarReceta.Size = new Size(180, 30);
        this.btnAgregarReceta.Click += this.btnAgregarReceta_Click;

        // dgvRecetas
        this.dgvRecetas.Location = new Point(20, 420);
        this.dgvRecetas.Size = new Size(870, 130);

        // FormProductos
        this.ClientSize = new Size(910, 565);
        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.dgvProductos);
        this.Controls.Add(this.lblSecNuevo);
        this.Controls.Add(this.lblNombre);
        this.Controls.Add(this.txtNombre);
        this.Controls.Add(this.lblPrecio);
        this.Controls.Add(this.txtPrecio);
        this.Controls.Add(this.chkActivo);
        this.Controls.Add(this.btnAgregarProd);
        this.Controls.Add(this.lblSecReceta);
        this.Controls.Add(this.lblProd);
        this.Controls.Add(this.cboProducto);
        this.Controls.Add(this.lblIng);
        this.Controls.Add(this.cboIngrediente);
        this.Controls.Add(this.lblCant);
        this.Controls.Add(this.txtCantidad);
        this.Controls.Add(this.btnAgregarReceta);
        this.Controls.Add(this.dgvRecetas);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Dark Kitchen — Productos y Recetas";
        ((System.ComponentModel.ISupportInitialize)this.dgvProductos).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.dgvRecetas).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label lblTitulo;
    private DataGridView dgvProductos;
    private Label lblSecNuevo;
    private Label lblNombre;
    private TextBox txtNombre;
    private Label lblPrecio;
    private TextBox txtPrecio;
    private CheckBox chkActivo;
    private Button btnAgregarProd;
    private Label lblSecReceta;
    private Label lblProd;
    private ComboBox cboProducto;
    private Label lblIng;
    private ComboBox cboIngrediente;
    private Label lblCant;
    private TextBox txtCantidad;
    private Button btnAgregarReceta;
    private DataGridView dgvRecetas;
}
