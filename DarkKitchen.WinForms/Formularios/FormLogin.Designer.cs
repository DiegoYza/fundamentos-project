using System.Drawing;
using System.Windows.Forms;

namespace DarkKitchen.WinForms.Formularios;

partial class FormLogin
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
        this.panelTarjeta = new Panel();
        this.lblTitulo = new Label();
        this.lblSubtitulo = new Label();
        this.lblUsuario = new Label();
        this.txtUsuario = new TextBox();
        this.lblContrasena = new Label();
        this.txtContrasena = new TextBox();
        this.btnIniciar = new Button();
        this.lnkRegistrar = new LinkLabel();
        this.lblNota = new Label();
        this.panelTarjeta.SuspendLayout();
        this.SuspendLayout();

        // panelTarjeta
        this.panelTarjeta.Controls.Add(this.lblUsuario);
        this.panelTarjeta.Controls.Add(this.txtUsuario);
        this.panelTarjeta.Controls.Add(this.lblContrasena);
        this.panelTarjeta.Controls.Add(this.txtContrasena);
        this.panelTarjeta.Controls.Add(this.btnIniciar);
        this.panelTarjeta.Controls.Add(this.lnkRegistrar);
        this.panelTarjeta.Location = new Point(85, 150);
        this.panelTarjeta.Size = new Size(330, 250);

        // lblTitulo
        this.lblTitulo.Text = "🍔  DARK KITCHEN";
        this.lblTitulo.Font = new Font("Segoe UI", 20f, FontStyle.Bold);
        this.lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
        this.lblTitulo.Location = new Point(0, 50);
        this.lblTitulo.Size = new Size(500, 40);

        // lblSubtitulo
        this.lblSubtitulo.Text = "Sistema de Gestión Integral";
        this.lblSubtitulo.Font = new Font("Segoe UI", 10f);
        this.lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
        this.lblSubtitulo.Location = new Point(0, 95);
        this.lblSubtitulo.Size = new Size(500, 25);

        // lblUsuario
        this.lblUsuario.Text = "Usuario";
        this.lblUsuario.Location = new Point(25, 25);
        this.lblUsuario.Size = new Size(120, 20);

        // txtUsuario
        this.txtUsuario.Location = new Point(25, 48);
        this.txtUsuario.Size = new Size(280, 27);

        // lblContrasena
        this.lblContrasena.Text = "Contraseña";
        this.lblContrasena.Location = new Point(25, 85);
        this.lblContrasena.Size = new Size(120, 20);

        // txtContrasena
        this.txtContrasena.Location = new Point(25, 108);
        this.txtContrasena.Size = new Size(280, 27);
        this.txtContrasena.UseSystemPasswordChar = true;

        // btnIniciar
        this.btnIniciar.Text = "INICIAR SESIÓN";
        this.btnIniciar.Location = new Point(25, 155);
        this.btnIniciar.Size = new Size(280, 40);
        this.btnIniciar.Click += this.btnIniciar_Click;

        // lnkRegistrar
        this.lnkRegistrar.Text = "¿No tienes cuenta? Registrarse";
        this.lnkRegistrar.Location = new Point(25, 210);
        this.lnkRegistrar.Size = new Size(280, 20);
        this.lnkRegistrar.TextAlign = ContentAlignment.MiddleCenter;
        this.lnkRegistrar.LinkColor = Color.FromArgb(123, 97, 255);
        this.lnkRegistrar.ActiveLinkColor = Color.White;
        this.lnkRegistrar.LinkClicked += this.lnkRegistrar_LinkClicked;

        // lblNota
        this.lblNota.Text = "Validación de texto plano contra la tabla Usuarios (modo educativo).";
        this.lblNota.Font = new Font("Segoe UI", 8f);
        this.lblNota.TextAlign = ContentAlignment.MiddleCenter;
        this.lblNota.Location = new Point(0, 415);
        this.lblNota.Size = new Size(500, 20);

        // FormLogin
        this.ClientSize = new Size(500, 450);
        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.lblSubtitulo);
        this.Controls.Add(this.panelTarjeta);
        this.Controls.Add(this.lblNota);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Dark Kitchen — Acceso";
        this.AcceptButton = this.btnIniciar;
        this.panelTarjeta.ResumeLayout(false);
        this.panelTarjeta.PerformLayout();
        this.ResumeLayout(false);
    }

    private Panel panelTarjeta;
    private Label lblTitulo;
    private Label lblSubtitulo;
    private Label lblUsuario;
    private TextBox txtUsuario;
    private Label lblContrasena;
    private TextBox txtContrasena;
    private Button btnIniciar;
    private LinkLabel lnkRegistrar;
    private Label lblNota;
}
