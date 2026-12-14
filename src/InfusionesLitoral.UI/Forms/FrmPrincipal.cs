using System.Reflection;
using System.Runtime.InteropServices;
using InfusionesLitoral.UI.Forms.AreasYRoles;
using InfusionesLitoral.UI.Forms.Asistencia;
using InfusionesLitoral.UI.Forms.Conceptos;
using InfusionesLitoral.UI.Forms.Empleados;
using InfusionesLitoral.UI.Forms.Liquidaciones;

namespace InfusionesLitoral.UI.Forms;

public partial class FrmPrincipal : Form
{
    private const int WM_SETREDRAW = 0x000B;

    private static readonly Color ColorMenuNormal = Color.FromArgb(30, 41, 59);
    private static readonly Color ColorMenuActivo = Color.FromArgb(15, 118, 110);

    private Form? _formularioActivo;
    private Button? _botonActivo;

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, bool wParam, int lParam);

    public FrmPrincipal()
    {
        InitializeComponent();
        typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.SetValue(pnlContenido, true);
    }

    private void AbrirFormulario(Form formularioHijo, Button botonMenu, string titulo)
    {
        if (_botonActivo is not null)
            _botonActivo.BackColor = ColorMenuNormal;

        _botonActivo = botonMenu;
        _botonActivo.BackColor = ColorMenuActivo;

        SendMessage(pnlContenido.Handle, WM_SETREDRAW, false, 0);
        pnlContenido.SuspendLayout();
        try
        {
            if (_formularioActivo is not null)
            {
                _formularioActivo.Close();
                _formularioActivo.Dispose();
            }

            _formularioActivo = formularioHijo;
            formularioHijo.TopLevel = false;
            formularioHijo.FormBorderStyle = FormBorderStyle.None;
            formularioHijo.Dock = DockStyle.Fill;

            pnlContenido.Controls.Clear();
            pnlContenido.Controls.Add(formularioHijo);
            lblTituloModulo.Text = titulo;
            formularioHijo.Show();
        }
        finally
        {
            pnlContenido.ResumeLayout(true);
            SendMessage(pnlContenido.Handle, WM_SETREDRAW, true, 0);
            pnlContenido.Refresh();
        }
    }

    private void MostrarModuloPendiente(string nombreModulo)
    {
        MessageBox.Show(
            $"El módulo '{nombreModulo}' todavía no está conectado.",
            "Módulo pendiente",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void btnAreasYRoles_Click(object? sender, EventArgs e)
        => AbrirFormulario(new FrmAreasYRoles(), btnAreasYRoles, "Áreas y Roles");

    private void btnEmpleados_Click(object? sender, EventArgs e)
        => AbrirFormulario(new FrmEmpleados(), btnEmpleados, "Empleados");

    private void btnConceptos_Click(object? sender, EventArgs e)
        => AbrirFormulario(new FrmConceptos(), btnConceptos, "Conceptos y Feriados");

    private void btnAsistencia_Click(object? sender, EventArgs e)
        => AbrirFormulario(new FrmAsistencia(), btnAsistencia, "Asistencia (Excel)");

    private void btnLiquidaciones_Click(object? sender, EventArgs e)
        => AbrirFormulario(new FrmLiquidaciones(), btnLiquidaciones, "Liquidaciones");
}
