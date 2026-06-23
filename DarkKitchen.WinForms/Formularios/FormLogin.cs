using System;
using System.Windows.Forms;
using DarkKitchen.Datos.Entidades;
using DarkKitchen.Negocio.Infraestructura;
using DarkKitchen.WinForms.Tema;

namespace DarkKitchen.WinForms.Formularios;

/// <summary>
/// Pantalla de acceso. Valida credenciales en texto plano contra la tabla Usuarios.
/// Permite registrar el primer usuario (la app arranca vacía: lienzo en blanco).
/// </summary>
public partial class FormLogin : Form
{
    public FormLogin()
    {
        InitializeComponent();
        AplicarTema();
    }

    private void AplicarTema()
    {
        EstiloControles.EstilizarFormulario(this);
        EstiloControles.EstilizarTarjeta(panelTarjeta);
        EstiloControles.EstilizarCampo(txtUsuario);
        EstiloControles.EstilizarCampo(txtContrasena);
        EstiloControles.EstilizarBotonPrimario(btnIniciar);
        lblSubtitulo.ForeColor = ColoresDark.TextoSecundario;
        lblNota.ForeColor = ColoresDark.TextoSecundario;
        lblTitulo.ForeColor = ColoresDark.AcentoPrimario;
    }

    private void btnIniciar_Click(object? sender, EventArgs e)
    {
        string usuario = txtUsuario.Text.Trim();
        string contrasena = txtContrasena.Text;

        if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasena))
        {
            MostrarAviso("Ingrese usuario y contraseña.");
            return;
        }

        using ContenedorServicios servicios = FabricaServicios.CrearContenedor();

        if (!servicios.Usuarios.ExisteAlgunUsuario())
        {
            MostrarAviso("No hay usuarios registrados todavía. Use 'Registrarse' para crear el primero.");
            return;
        }

        Usuario? autenticado = servicios.Usuarios.ValidarLogin(usuario, contrasena);
        if (autenticado is null)
        {
            MostrarAviso("Usuario o contraseña incorrectos.");
            return;
        }

        // Abrir el panel principal y ocultar el login.
        var principal = new FormPrincipal(autenticado);
        this.Hide();
        principal.FormClosed += (_, _) => this.Close();
        principal.Show();
    }

    private void lnkRegistrar_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        using var registro = new FormRegistro();
        registro.ShowDialog(this);

        if (!string.IsNullOrEmpty(registro.UsuarioCreado))
        {
            txtUsuario.Text = registro.UsuarioCreado;
            txtContrasena.Focus();
        }
    }

    private void MostrarAviso(string mensaje)
    {
        MessageBox.Show(mensaje, "Acceso", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
