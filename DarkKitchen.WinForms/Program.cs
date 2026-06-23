using DarkKitchen.WinForms.Formularios;

namespace DarkKitchen.WinForms;

static class Program
{
    /// <summary>
    /// Punto de entrada de la aplicación. Arranca en la pantalla de Login.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormLogin());
    }
}
