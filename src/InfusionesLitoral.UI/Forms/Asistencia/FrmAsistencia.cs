using System.Globalization;
using System.Text;
using InfusionesLitoral.BLL.Services;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.UI.Forms.Asistencia;

public partial class FrmAsistencia : Form
{
    private const string OpcionTodos = "(Todos)";

    private readonly AsistenciaService _asistenciaService = new();
    private readonly EmpleadoService _empleadoService = new();

    public FrmAsistencia()
    {
        InitializeComponent();
    }

    private void FrmAsistencia_Load(object? sender, EventArgs e)
    {
        var cultura = new CultureInfo("es-AR");
        for (int mes = 1; mes <= 12; mes++)
            cboMes.Items.Add(cultura.TextInfo.ToTitleCase(cultura.DateTimeFormat.GetMonthName(mes)));

        nudAnio.Value = DateTime.Today.Year;
        cboMes.SelectedIndex = DateTime.Today.Month - 1;

        CargarEmpleados();
        Buscar();
    }

    private void CargarEmpleados()
    {
        cboEmpleado.Items.Clear();
        cboEmpleado.Items.Add(OpcionTodos);
        foreach (var empleado in _empleadoService.ObtenerTodos())
            cboEmpleado.Items.Add(empleado); // se muestra con Empleado.ToString(): "1001 - Pérez, Juan"

        cboEmpleado.SelectedIndex = 0;
    }

    private void btnBuscar_Click(object? sender, EventArgs e)
    {
        Buscar();
    }

    private void Buscar()
    {
        int anio = (int)nudAnio.Value;
        int mes = cboMes.SelectedIndex + 1;
        int? empleadoId = (cboEmpleado.SelectedItem as Empleado)?.Id;

        var resultado = _asistenciaService.ObtenerPorPeriodo(anio, mes, empleadoId);
        if (resultado.IsFailure)
        {
            MessageBox.Show(resultado.Error, "Asistencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var registros = resultado.Value!;

        // Proyectamos a un objeto "de pantalla" con columnas legibles
        dgvAsistencia.DataSource = registros
            .Select(r => new
            {
                Fecha = r.Fecha.ToString("ddd dd/MM/yyyy", new CultureInfo("es-AR")),
                Legajo = r.Empleado?.Legajo,
                Empleado = r.Empleado?.NombreCompleto,
                Entrada = r.HoraEntrada.ToString(@"hh\:mm"),
                Salida = r.HoraSalida.ToString(@"hh\:mm"),
                DemoraMin = r.MinutosDemora,
                HorasExtras = r.HorasExtras
            })
            .ToList();

        if (dgvAsistencia.Columns["DemoraMin"] is { } colDemora)
            colDemora.HeaderText = "Demora (min)";
        if (dgvAsistencia.Columns["HorasExtras"] is { } colExtras)
            colExtras.HeaderText = "Horas extras";

        int diasConDemora = registros.Count(r => r.MinutosDemora >= 15);
        decimal totalExtras = registros.Sum(r => r.HorasExtras);
        lblResumen.Text = $"Registros: {registros.Count}   |   Días con demora ≥ 15 min: {diasConDemora}   |   Horas extras: {totalExtras:N2}";
    }

    private void btnImportar_Click(object? sender, EventArgs e)
    {
        using var dialogo = new OpenFileDialog
        {
            Title = "Seleccionar archivo de registros",
            Filter = "Libro de Excel (*.xlsx)|*.xlsx"
        };

        if (dialogo.ShowDialog(this) != DialogResult.OK)
            return;

        Cursor = Cursors.WaitCursor;
        var resultado = _asistenciaService.ImportarDesdeExcel(dialogo.FileName);
        Cursor = Cursors.Default;

        if (resultado.IsFailure)
        {
            MessageBox.Show(resultado.Error, "Importación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var datos = resultado.Value!;
        var mensaje = new StringBuilder();
        mensaje.AppendLine($"Empleados creados: {datos.EmpleadosCreados}");
        mensaje.AppendLine($"Empleados que ya existían: {datos.EmpleadosExistentes}");
        mensaje.AppendLine($"Registros de asistencia importados: {datos.RegistrosImportados}");
        mensaje.AppendLine($"Registros duplicados omitidos: {datos.RegistrosDuplicadosOmitidos}");

        if (datos.Advertencias.Count > 0)
        {
            mensaje.AppendLine();
            mensaje.AppendLine("Advertencias:");
            foreach (var advertencia in datos.Advertencias.Take(10))
                mensaje.AppendLine($"• {advertencia}");
            if (datos.Advertencias.Count > 10)
                mensaje.AppendLine($"... y {datos.Advertencias.Count - 10} más.");
        }

        MessageBox.Show(mensaje.ToString(), "Importación finalizada", MessageBoxButtons.OK, MessageBoxIcon.Information);

        CargarEmpleados();
        Buscar();
    }
}
