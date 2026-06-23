using System;
using System.Windows.Forms;
using DarkKitchen.Negocio.Infraestructura;
using DarkKitchen.WinForms.Tema;

namespace DarkKitchen.WinForms.Formularios;

/// <summary>
/// Registro simple de usuario (texto plano). Crea el primer usuario del sistema.
/// </summary>
public partial class FormRegistro : Form
{
    /// <summary>Nombre del usuario creado (vacío si se canceló).</summary>
    public string UsuarioCreado { get; private set; } = string.Empty;

    public FormRegistro()
    {
        InitializeComponent();
        AplicarTema();
    }

    private void AplicarTema()
    {
        EstiloControles.EstilizarFormulario(this);
        EstiloControles.EstilizarCampo(txtUsuario);
        EstiloControles.EstilizarCampo(txtContrasena);
        EstiloControles.EstilizarBotonPrimario(btnCrear);
        EstiloControles.EstilizarBotonSecundario(btnCancelar);
        cboRol.BackColor = ColoresDark.FondoCampo;
        cboRol.ForeColor = ColoresDark.TextoPrincipal;
        cboRol.FlatStyle = FlatStyle.Flat;
        lblTitulo.ForeColor = ColoresDark.AcentoPrimario;
    }

    private void btnCrear_Click(object? sender, EventArgs e)
    {
        string usuario = txtUsuario.Text.Trim();
        string contrasena = txtContrasena.Text;
        string rol = cboRol.SelectedItem?.ToString() ?? "Empleado";

        if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasena))
        {
            MessageBox.Show("Complete usuario y contraseña.", "Registro",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            using ContenedorServicios servicios = FabricaServicios.CrearContenedor();
            servicios.Usuarios.Registrar(usuario, contrasena, rol);

            UsuarioCreado = usuario;
            MessageBox.Show("Usuario creado correctamente. Ya puede iniciar sesión.", "Registro",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "No se pudo registrar",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnCancelar_Click(object? sender, EventArgs e) => Close();
}
