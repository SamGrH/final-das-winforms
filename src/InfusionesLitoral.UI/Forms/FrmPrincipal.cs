using InfusionesLitoral.UI.Forms.AreasYRoles;
using InfusionesLitoral.UI.Forms.Asistencia;
using InfusionesLitoral.UI.Forms.Conceptos;
using InfusionesLitoral.UI.Forms.Empleados;

namespace InfusionesLitoral.UI.Forms;

public partial class FrmPrincipal : Form
{
    private static readonly Color ColorMenuNormal = Color.FromArgb(30, 41, 59);
    private static readonly Color ColorMenuActivo = Color.FromArgb(15, 118, 110);

    private Form? _formularioActivo;
    private Button? _botonActivo;

    public FrmPrincipal()
    {
        InitializeComponent();
    }

    private void AbrirFormulario(Form formularioHijo, Button botonMenu, string titulo)
    {
        if (_formularioActivo is not null)
        {
            _formularioActivo.Close();
            _formularioActivo.Dispose();
        }

        if (_botonActivo is not null)
            _botonActivo.BackColor = ColorMenuNormal;

        _botonActivo = botonMenu;
        _botonActivo.BackColor = ColorMenuActivo;

        _formularioActivo = formularioHijo;
        formularioHijo.TopLevel = false;
        formularioHijo.FormBorderStyle = FormBorderStyle.None;
        formularioHijo.Dock = DockStyle.Fill;

        pnlContenido.Controls.Clear();
        pnlContenido.Controls.Add(formularioHijo);
        lblTituloModulo.Text = titulo;
        formularioHijo.Show();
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
        => MostrarModuloPendiente("Liquidaciones");
}
