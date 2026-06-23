using System.Drawing;
using System.Windows.Forms;

namespace DarkKitchen.WinForms.Formularios;

partial class FormGastos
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
        this.lblDescripcion = new Label();
        this.txtDescripcion = new TextBox();
        this.lblMonto = new Label();
        this.txtMonto = new TextBox();
        this.lblFecha = new Label();
        this.dtpFecha = new DateTimePicker();
        this.btnAgregar = new Button();
        this.dgvGastos = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)this.dgvGastos).BeginInit();
        this.SuspendLayout();

        // lblTitulo
        this.lblTitulo.Text = "GASTOS OPERATIVOS";
        this.lblTitulo.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
        this.lblTitulo.Location = new Point(20, 15);
        this.lblTitulo.Size = new Size(500, 32);

        // lblDescripcion
        this.lblDescripcion.Text = "Descripción";
        this.lblDescripcion.Location = new Point(20, 60);
        this.lblDescripcion.Size = new Size(200, 20);
        // txtDescripcion
        this.txtDescripcion.Location = new Point(20, 82);
        this.txtDescripcion.Size = new Size(260, 27);

        // lblMonto
        this.lblMonto.Text = "Monto";
        this.lblMonto.Location = new Point(300, 60);
        this.lblMonto.Size = new Size(120, 20);
        // txtMonto
        this.txtMonto.Location = new Point(300, 82);
        this.txtMonto.Size = new Size(120, 27);

        // lblFecha
        this.lblFecha.Text = "Fecha";
        this.lblFecha.Location = new Point(440, 60);
        this.lblFecha.Size = new Size(120, 20);
        // dtpFecha
        this.dtpFecha.Location = new Point(440, 82);
        this.dtpFecha.Size = new Size(140, 27);
        this.dtpFecha.Format = DateTimePickerFormat.Short;

        // btnAgregar
        this.btnAgregar.Text = "+ Registrar Gasto";
        this.btnAgregar.Location = new Point(20, 122);
        this.btnAgregar.Size = new Size(200, 35);
        this.btnAgregar.Click += this.btnAgregar_Click;

        // dgvGastos
        this.dgvGastos.Location = new Point(20, 175);
        this.dgvGastos.Size = new Size(560, 250);
        this.dgvGastos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        // FormGastos
        this.ClientSize = new Size(600, 445);
        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.lblDescripcion);
        this.Controls.Add(this.txtDescripcion);
        this.Controls.Add(this.lblMonto);
        this.Controls.Add(this.txtMonto);
        this.Controls.Add(this.lblFecha);
        this.Controls.Add(this.dtpFecha);
        this.Controls.Add(this.btnAgregar);
        this.Controls.Add(this.dgvGastos);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Dark Kitchen — Gastos Operativos";
        ((System.ComponentModel.ISupportInitialize)this.dgvGastos).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label lblTitulo;
    private Label lblDescripcion;
    private TextBox txtDescripcion;
    private Label lblMonto;
    private TextBox txtMonto;
    private Label lblFecha;
    private DateTimePicker dtpFecha;
    private Button btnAgregar;
    private DataGridView dgvGastos;
}
