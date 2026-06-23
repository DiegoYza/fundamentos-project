using System.Drawing;
using System.Windows.Forms;

namespace DarkKitchen.WinForms.Formularios;

partial class FormInventario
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
        this.dgvIngredientes = new DataGridView();
        this.lblSecNuevo = new Label();
        this.lblNombre = new Label();
        this.txtNombre = new TextBox();
        this.lblStock = new Label();
        this.txtStock = new TextBox();
        this.lblUnidad = new Label();
        this.txtUnidad = new TextBox();
        this.lblCosto = new Label();
        this.txtCosto = new TextBox();
        this.btnAgregar = new Button();
        this.lblSecMerma = new Label();
        this.lblIngMerma = new Label();
        this.cboIngrediente = new ComboBox();
        this.lblCantMerma = new Label();
        this.txtCantidadMerma = new TextBox();
        this.lblMotivo = new Label();
        this.txtMotivo = new TextBox();
        this.btnMerma = new Button();
        ((System.ComponentModel.ISupportInitialize)this.dgvIngredientes).BeginInit();
        this.SuspendLayout();

        // lblTitulo
        this.lblTitulo.Text = "GESTIÓN DE INVENTARIO";
        this.lblTitulo.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
        this.lblTitulo.Location = new Point(20, 15);
        this.lblTitulo.Size = new Size(500, 32);

        // dgvIngredientes
        this.dgvIngredientes.Location = new Point(20, 55);
        this.dgvIngredientes.Size = new Size(850, 220);
        this.dgvIngredientes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        // lblSecNuevo
        this.lblSecNuevo.Text = "Nuevo ingrediente";
        this.lblSecNuevo.Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold);
        this.lblSecNuevo.Location = new Point(20, 290);
        this.lblSecNuevo.Size = new Size(300, 24);

        // lblNombre
        this.lblNombre.Text = "Nombre";
        this.lblNombre.Location = new Point(20, 322);
        this.lblNombre.Size = new Size(180, 20);
        // txtNombre
        this.txtNombre.Location = new Point(20, 344);
        this.txtNombre.Size = new Size(220, 27);

        // lblStock
        this.lblStock.Text = "Stock inicial";
        this.lblStock.Location = new Point(260, 322);
        this.lblStock.Size = new Size(120, 20);
        // txtStock
        this.txtStock.Location = new Point(260, 344);
        this.txtStock.Size = new Size(110, 27);

        // lblUnidad
        this.lblUnidad.Text = "Unidad (kg, u, L)";
        this.lblUnidad.Location = new Point(390, 322);
        this.lblUnidad.Size = new Size(130, 20);
        // txtUnidad
        this.txtUnidad.Location = new Point(390, 344);
        this.txtUnidad.Size = new Size(110, 27);

        // lblCosto
        this.lblCosto.Text = "Costo por unidad";
        this.lblCosto.Location = new Point(520, 322);
        this.lblCosto.Size = new Size(130, 20);
        // txtCosto
        this.txtCosto.Location = new Point(520, 344);
        this.txtCosto.Size = new Size(110, 27);

        // btnAgregar
        this.btnAgregar.Text = "+ Agregar";
        this.btnAgregar.Location = new Point(650, 343);
        this.btnAgregar.Size = new Size(130, 30);
        this.btnAgregar.Click += this.btnAgregar_Click;

        // lblSecMerma
        this.lblSecMerma.Text = "Registrar merma manual";
        this.lblSecMerma.Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold);
        this.lblSecMerma.Location = new Point(20, 400);
        this.lblSecMerma.Size = new Size(300, 24);

        // lblIngMerma
        this.lblIngMerma.Text = "Ingrediente";
        this.lblIngMerma.Location = new Point(20, 432);
        this.lblIngMerma.Size = new Size(180, 20);
        // cboIngrediente
        this.cboIngrediente.Location = new Point(20, 454);
        this.cboIngrediente.Size = new Size(220, 28);
        this.cboIngrediente.DropDownStyle = ComboBoxStyle.DropDownList;

        // lblCantMerma
        this.lblCantMerma.Text = "Cantidad";
        this.lblCantMerma.Location = new Point(260, 432);
        this.lblCantMerma.Size = new Size(120, 20);
        // txtCantidadMerma
        this.txtCantidadMerma.Location = new Point(260, 454);
        this.txtCantidadMerma.Size = new Size(110, 27);

        // lblMotivo
        this.lblMotivo.Text = "Motivo";
        this.lblMotivo.Location = new Point(390, 432);
        this.lblMotivo.Size = new Size(240, 20);
        // txtMotivo
        this.txtMotivo.Location = new Point(390, 454);
        this.txtMotivo.Size = new Size(240, 27);

        // btnMerma
        this.btnMerma.Text = "🗑 Registrar Merma";
        this.btnMerma.Location = new Point(650, 453);
        this.btnMerma.Size = new Size(130, 30);
        this.btnMerma.Click += this.btnMerma_Click;

        // FormInventario
        this.ClientSize = new Size(890, 520);
        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.dgvIngredientes);
        this.Controls.Add(this.lblSecNuevo);
        this.Controls.Add(this.lblNombre);
        this.Controls.Add(this.txtNombre);
        this.Controls.Add(this.lblStock);
        this.Controls.Add(this.txtStock);
        this.Controls.Add(this.lblUnidad);
        this.Controls.Add(this.txtUnidad);
        this.Controls.Add(this.lblCosto);
        this.Controls.Add(this.txtCosto);
        this.Controls.Add(this.btnAgregar);
        this.Controls.Add(this.lblSecMerma);
        this.Controls.Add(this.lblIngMerma);
        this.Controls.Add(this.cboIngrediente);
        this.Controls.Add(this.lblCantMerma);
        this.Controls.Add(this.txtCantidadMerma);
        this.Controls.Add(this.lblMotivo);
        this.Controls.Add(this.txtMotivo);
        this.Controls.Add(this.btnMerma);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Dark Kitchen — Inventario";
        ((System.ComponentModel.ISupportInitialize)this.dgvIngredientes).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label lblTitulo;
    private DataGridView dgvIngredientes;
    private Label lblSecNuevo;
    private Label lblNombre;
    private TextBox txtNombre;
    private Label lblStock;
    private TextBox txtStock;
    private Label lblUnidad;
    private TextBox txtUnidad;
    private Label lblCosto;
    private TextBox txtCosto;
    private Button btnAgregar;
    private Label lblSecMerma;
    private Label lblIngMerma;
    private ComboBox cboIngrediente;
    private Label lblCantMerma;
    private TextBox txtCantidadMerma;
    private Label lblMotivo;
    private TextBox txtMotivo;
    private Button btnMerma;
}
