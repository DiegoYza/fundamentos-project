using System.Drawing;

namespace DarkKitchen.WinForms.Tema;

/// <summary>
/// Paleta de colores del tema oscuro (Dark Mode) del sistema, según los planos.
/// </summary>
public static class ColoresDark
{
    /// <summary>Fondo principal de los formularios.</summary>
    public static readonly Color FondoPrincipal = Color.FromArgb(30, 30, 46);    // #1E1E2E

    /// <summary>Fondo de paneles / tarjetas.</summary>
    public static readonly Color FondoPanel = Color.FromArgb(39, 41, 61);        // #27293D

    /// <summary>Acento primario (botones principales).</summary>
    public static readonly Color AcentoPrimario = Color.FromArgb(123, 97, 255);  // #7B61FF

    /// <summary>Acento positivo (ganancias / OK).</summary>
    public static readonly Color Positivo = Color.FromArgb(76, 175, 80);         // #4CAF50

    /// <summary>Acento negativo (pérdidas / alertas críticas).</summary>
    public static readonly Color Negativo = Color.FromArgb(255, 82, 82);         // #FF5252

    /// <summary>Acento de advertencia (stock bajo).</summary>
    public static readonly Color Advertencia = Color.FromArgb(255, 183, 77);     // #FFB74D

    /// <summary>Texto principal.</summary>
    public static readonly Color TextoPrincipal = Color.FromArgb(234, 234, 234); // #EAEAEA

    /// <summary>Texto secundario / tenue.</summary>
    public static readonly Color TextoSecundario = Color.FromArgb(154, 154, 154);// #9A9A9A

    /// <summary>Fondo de cajas de texto.</summary>
    public static readonly Color FondoCampo = Color.FromArgb(46, 48, 71);        // un poco más claro que el panel
}
