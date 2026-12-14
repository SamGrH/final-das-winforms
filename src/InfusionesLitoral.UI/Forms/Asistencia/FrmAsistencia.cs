using System.Globalization;
using System.Text;
using InfusionesLitoral.BLL.Services;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.UI.Forms.Asistencia;

public partial class FrmAsistencia : Form
{
    private const string OpcionTodos = "(Todos)";
    private static readonly CultureInfo CulturaAr = new("es-AR");

    private readonly AsistenciaService _asistenciaService = new();
    private readonly EmpleadoService _empleadoService = new();

    private Label _lblSinDatos = null!;
    private bool _cargandoFiltros;

    public FrmAsistencia()
    {
        InitializeComponent();
    }

    private void FrmAsistencia_Load(object? sender, EventArgs e)
    {
        try
        {
            InicializarEmptyState();

            _cargandoFiltros = true;
            try
            {
                for (int mes = 1; mes <= 12; mes++)
                    cboMes.Items.Add(CulturaAr.TextInfo.ToTitleCase(CulturaAr.DateTimeFormat.GetMonthName(mes)));

                nudAnio.Value = DateTime.Today.Year;
                cboMes.SelectedIndex = DateTime.Today.Month - 1;

                CargarEmpleados();
                SeleccionarUltimoPeriodoConDatos();

                nudAnio.ValueChanged += Filtro_Changed;
                cboMes.SelectedIndexChanged += Filtro_Changed;
                cboEmpleado.SelectedIndexChanged += Filtro_Changed;
            }
            finally
            {
                _cargandoFiltros = false;
            }

            Buscar();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("Error al cargar la pantalla de asistencia.", ex);
        }
    }

    private void InicializarEmptyState()
    {
        _lblSinDatos = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(100, 116, 139),
            BackColor = Color.White,
            Visible = false
        };

        dgvAsistencia.Controls.Add(_lblSinDatos);
    }

    private void SeleccionarUltimoPeriodoConDatos()
    {
        var periodos = _asistenciaService.ObtenerPeriodosConDatos();
        if (periodos.Count == 0) return;

        var ultimo = periodos[0];
        if (ultimo.Anio >= nudAnio.Minimum && ultimo.Anio <= nudAnio.Maximum)
            nudAnio.Value = ultimo.Anio;

        if (ultimo.Mes >= 1 && ultimo.Mes <= 12)
            cboMes.SelectedIndex = ultimo.Mes - 1;
    }

    private void CargarEmpleados()
    {
        var seleccionAnterior = (cboEmpleado.SelectedItem as Empleado)?.Id;

        cboEmpleado.Items.Clear();
        cboEmpleado.Items.Add(OpcionTodos);
        foreach (var empleado in _empleadoService.ObtenerTodos())
            cboEmpleado.Items.Add(empleado);

        if (seleccionAnterior.HasValue)
        {
            var match = cboEmpleado.Items.OfType<Empleado>().FirstOrDefault(e => e.Id == seleccionAnterior.Value);
            cboEmpleado.SelectedItem = match ?? cboEmpleado.Items[0];
        }
        else
        {
            cboEmpleado.SelectedIndex = 0;
        }
    }

    private void Filtro_Changed(object? sender, EventArgs e)
    {
        if (_cargandoFiltros) return;

        try
        {
            Buscar();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("Error al consultar los registros de asistencia.", ex);
        }
    }

    private void btnBuscar_Click(object? sender, EventArgs e)
    {
        try
        {
            Buscar();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("Error al consultar los registros de asistencia.", ex);
        }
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

        dgvAsistencia.DataSource = registros
            .Select(r => new
            {
                Fecha = r.Fecha.ToString("ddd dd/MM/yyyy", CulturaAr),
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

        if (registros.Count == 0)
        {
            MostrarEmptyState(anio, mes, empleadoId, (cboEmpleado.SelectedItem as Empleado)?.NombreCompleto);
            lblResumen.Text = string.Empty;
            return;
        }

        _lblSinDatos.Visible = false;

        var resumen = _asistenciaService.CalcularResumen(registros);
        string extrasTexto = resumen.TotalHorasExtras.ToString("N2", CulturaAr);

        if (empleadoId.HasValue && cboEmpleado.SelectedItem is Empleado empSeleccionado)
        {
            lblResumen.Text = $"{empSeleccionado.NombreCompleto}   ·   {resumen.CantidadRegistros} registros   ·   {resumen.DiasConDemoraPenalizable} {(resumen.DiasConDemoraPenalizable == 1 ? "día" : "días")} con demora ≥ 15 min   ·   {extrasTexto} hs extras";
        }
        else
        {
            lblResumen.Text = $"Todos ({resumen.CantidadEmpleados} empleados)   ·   {resumen.CantidadRegistros} registros   ·   {resumen.DiasConDemoraPenalizable} {(resumen.DiasConDemoraPenalizable == 1 ? "ingreso" : "ingresos")} con demora ≥ 15 min   ·   {extrasTexto} hs extras totales";
        }
    }

    private void MostrarEmptyState(int anio, int mes, int? empleadoId, string? nombreEmpleado)
    {
        var periodos = _asistenciaService.ObtenerPeriodosConDatos(empleadoId);
        var mesNombre = CulturaAr.TextInfo.ToTitleCase(CulturaAr.DateTimeFormat.GetMonthName(mes));

        if (empleadoId.HasValue)
        {
            if (periodos.Count == 0)
            {
                _lblSinDatos.Text = $"No hay registros de asistencia cargados para {nombreEmpleado}.";
            }
            else
            {
                var listaPeriodos = string.Join(", ", periodos.Select(p =>
                    $"{CulturaAr.TextInfo.ToTitleCase(CulturaAr.DateTimeFormat.GetMonthName(p.Mes))} {p.Anio}"));
                _lblSinDatos.Text = $"No hay registros de asistencia para {nombreEmpleado} en {mesNombre} {anio}.\nPeríodos con datos de este empleado: {listaPeriodos}.";
            }
        }
        else if (periodos.Count == 0)
        {
            _lblSinDatos.Text = "Todavía no hay registros de asistencia cargados.\nUsá el botón 'Importar desde Excel...' para cargar Registros.xlsx.";
        }
        else
        {
            var listaPeriodos = string.Join(", ", periodos.Select(p =>
                $"{CulturaAr.TextInfo.ToTitleCase(CulturaAr.DateTimeFormat.GetMonthName(p.Mes))} {p.Anio}"));
            _lblSinDatos.Text = $"No hay registros de asistencia para {mesNombre} {anio}.\nPeríodos con datos cargados: {listaPeriodos}.";
        }

        _lblSinDatos.Visible = true;
        _lblSinDatos.BringToFront();
    }

    private void btnImportar_Click(object? sender, EventArgs e)
    {
        try
        {
            using var dialogo = new OpenFileDialog
            {
                Title = "Seleccionar archivo de registros",
                Filter = "Libro de Excel (*.xlsx)|*.xlsx"
            };

            if (dialogo.ShowDialog(this) != DialogResult.OK)
                return;

            Cursor = Cursors.WaitCursor;
            Entities.Common.Result<Entities.DTOs.ImportacionResultado> resultado;
            try
            {
                resultado = _asistenciaService.ImportarDesdeExcel(dialogo.FileName);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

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

            _cargandoFiltros = true;
            try
            {
                CargarEmpleados();
                SeleccionarUltimoPeriodoConDatos();
            }
            finally
            {
                _cargandoFiltros = false;
            }

            Buscar();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("No se pudo completar la importación.", ex);
        }
    }

    private static void MostrarErrorInfraestructura(string contexto, Exception ex)
    {
        MessageBox.Show(
            $"{contexto}\n\nDetalle: {ex.GetBaseException().Message}",
            "Error inesperado",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
