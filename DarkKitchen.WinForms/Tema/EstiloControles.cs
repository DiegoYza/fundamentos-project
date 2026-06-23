using System.Drawing;
using System.Windows.Forms;

namespace DarkKitchen.WinForms.Tema;

/// <summary>
/// Helpers para aplicar el tema oscuro a los controles nativos de WinForms,
/// evitando repetir configuraciones de color en cada formulario.
/// </summary>
public static class EstiloControles
{
    /// <summary>Aplica el fondo oscuro y la fuente base a un formulario.</summary>
    public static void EstilizarFormulario(Form form)
    {
        form.BackColor = ColoresDark.FondoPrincipal;
        form.ForeColor = ColoresDark.TextoPrincipal;
        form.Font = new Font("Segoe UI", 9.75f);
    }

    /// <summary>Estiliza un botón como acción primaria (violeta).</summary>
    public static void EstilizarBotonPrimario(Button boton)
    {
        boton.FlatStyle = FlatStyle.Flat;
        boton.FlatAppearance.BorderSize = 0;
        boton.BackColor = ColoresDark.AcentoPrimario;
        boton.ForeColor = Color.White;
        boton.Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold);
        boton.Cursor = Cursors.Hand;
    }

    /// <summary>Estiliza un botón secundario (gris oscuro).</summary>
    public static void EstilizarBotonSecundario(Button boton)
    {
        boton.FlatStyle = FlatStyle.Flat;
        boton.FlatAppearance.BorderSize = 1;
        boton.FlatAppearance.BorderColor = ColoresDark.TextoSecundario;
        boton.BackColor = ColoresDark.FondoPanel;
        boton.ForeColor = ColoresDark.TextoPrincipal;
        boton.Cursor = Cursors.Hand;
    }

    /// <summary>Estiliza una caja de texto.</summary>
    public static void EstilizarCampo(TextBox campo)
    {
        campo.BorderStyle = BorderStyle.FixedSingle;
        campo.BackColor = ColoresDark.FondoCampo;
        campo.ForeColor = ColoresDark.TextoPrincipal;
    }

    /// <summary>Estiliza un panel como tarjeta.</summary>
    public static void EstilizarTarjeta(Panel panel)
    {
        panel.BackColor = ColoresDark.FondoPanel;
    }

    /// <summary>Aplica tema oscuro a un DataGridView.</summary>
    public static void EstilizarGrilla(DataGridView grilla)
    {
        grilla.EnableHeadersVisualStyles = false;
        grilla.BackgroundColor = ColoresDark.FondoPanel;
        grilla.BorderStyle = BorderStyle.None;
        grilla.GridColor = ColoresDark.FondoCampo;
        grilla.ColumnHeadersDefaultCellStyle.BackColor = ColoresDark.AcentoPrimario;
        grilla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grilla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);
        grilla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grilla.ColumnHeadersHeight = 34;
        grilla.DefaultCellStyle.BackColor = ColoresDark.FondoPanel;
        grilla.DefaultCellStyle.ForeColor = ColoresDark.TextoPrincipal;
        grilla.DefaultCellStyle.SelectionBackColor = ColoresDark.AcentoPrimario;
        grilla.DefaultCellStyle.SelectionForeColor = Color.White;
        grilla.RowHeadersVisible = false;
        grilla.AllowUserToAddRows = false;
        grilla.AllowUserToResizeRows = false;
        grilla.ReadOnly = true;
        grilla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grilla.RowTemplate.Height = 30;
    }
}
