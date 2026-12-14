using InfusionesLitoral.BLL.Services;
using InfusionesLitoral.UI.Forms;

namespace InfusionesLitoral.UI;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            new DatabaseService().Inicializar();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"No se pudo inicializar la base de datos.\n\nDetalle: {ex.Message}",
                "Error de inicio",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        Application.Run(new FrmPrincipal());
    }
}
