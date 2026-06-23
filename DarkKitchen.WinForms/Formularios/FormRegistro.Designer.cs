using System.Drawing;
using System.Windows.Forms;

namespace DarkKitchen.WinForms.Formularios;

partial class FormRegistro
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
        this.lblUsuario = new Label();
        this.txtUsuario = new TextBox();
        this.lblContrasena = new Label();
        this.txtContrasena = new TextBox();
        this.lblRol = new Label();
        this.cboRol = new ComboBox();
        this.btnCrear = new Button();
        this.btnCancelar = new Button();
        this.SuspendLayout();

        // lblTitulo
        this.lblTitulo.Text = "Crear cuenta";
        this.lblTitulo.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
        this.lblTitulo.Location = new Point(25, 20);
        this.lblTitulo.Size = new Size(330, 35);

        // lblUsuario
        this.lblUsuario.Text = "Nombre de usuario";
        this.lblUsuario.Location = new Point(25, 70);
        this.lblUsuario.Size = new Size(180, 20);

        // txtUsuario
        this.txtUsuario.Location = new Point(25, 93);
        this.txtUsuario.Size = new Size(310, 27);

        // lblContrasena
        this.lblContrasena.Text = "Contraseña";
        this.lblContrasena.Location = new Point(25, 130);
        this.lblContrasena.Size = new Size(180, 20);

        // txtContrasena
        this.txtContrasena.Location = new Point(25, 153);
        this.txtContrasena.Size = new Size(310, 27);
        this.txtContrasena.UseSystemPasswordChar = true;

        // lblRol
        this.lblRol.Text = "Rol";
        this.lblRol.Location = new Point(25, 190);
        this.lblRol.Size = new Size(180, 20);

        // cboRol
        this.cboRol.Location = new Point(25, 213);
        this.cboRol.Size = new Size(310, 28);
        this.cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboRol.Items.AddRange(new object[] { "Administrador", "Empleado" });
        this.cboRol.SelectedIndex = 0;

        // btnCrear
        this.btnCrear.Text = "CREAR CUENTA";
        this.btnCrear.Location = new Point(25, 260);
        this.btnCrear.Size = new Size(190, 40);
        this.btnCrear.Click += this.btnCrear_Click;

        // btnCancelar
        this.btnCancelar.Text = "Cancelar";
        this.btnCancelar.Location = new Point(225, 260);
        this.btnCancelar.Size = new Size(110, 40);
        this.btnCancelar.Click += this.btnCancelar_Click;

        // FormRegistro
        this.ClientSize = new Size(360, 330);
        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.lblUsuario);
        this.Controls.Add(this.txtUsuario);
        this.Controls.Add(this.lblContrasena);
        this.Controls.Add(this.txtContrasena);
        this.Controls.Add(this.lblRol);
        this.Controls.Add(this.cboRol);
        this.Controls.Add(this.btnCrear);
        this.Controls.Add(this.btnCancelar);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Registro de usuario";
        this.AcceptButton = this.btnCrear;
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label lblTitulo;
    private Label lblUsuario;
    private TextBox txtUsuario;
    private Label lblContrasena;
    private TextBox txtContrasena;
    private Label lblRol;
    private ComboBox cboRol;
    private Button btnCrear;
    private Button btnCancelar;
}
