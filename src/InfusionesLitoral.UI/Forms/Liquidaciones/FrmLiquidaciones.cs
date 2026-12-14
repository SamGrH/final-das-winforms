using System.Globalization;
using InfusionesLitoral.BLL.Services;
using InfusionesLitoral.Entities.Enums;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.UI.Forms.Liquidaciones;

public partial class FrmLiquidaciones : Form
{
    private readonly LiquidacionService _liquidacionService = new();
    private readonly CultureInfo _cultura = new("es-AR");

    // Recibos del período que se está mostrando (ya traen sus Detalles por el Include del repositorio)
    private List<Liquidacion> _liquidaciones = new();
    private bool _cargandoFiltros;
    private bool _cargandoGrilla;
    private Font? _fuenteNegrita;

    public FrmLiquidaciones()
    {
        InitializeComponent();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _fuenteNegrita?.Dispose();
        _fuenteNegrita = null;
        base.OnFormClosed(e);
    }

    private void FrmLiquidaciones_Load(object? sender, EventArgs e)
    {
        try
        {
            _fuenteNegrita = new Font(dgvLiquidaciones.Font, FontStyle.Bold);

            _cargandoFiltros = true;
            try
            {
                for (int mes = 1; mes <= 12; mes++)
                    cboMes.Items.Add(_cultura.TextInfo.ToTitleCase(_cultura.DateTimeFormat.GetMonthName(mes)));

                // Por defecto se propone el último período con asistencias cargadas (o el mes anterior si no hay ninguno)
                var mesAnterior = DateTime.Today.AddMonths(-1);
                nudAnio.Value = Math.Clamp(mesAnterior.Year, (int)nudAnio.Minimum, (int)nudAnio.Maximum);
                cboMes.SelectedIndex = mesAnterior.Month - 1;

                var periodos = _liquidacionService.ObtenerPeriodosConAsistencia();
                if (periodos.Count > 0)
                {
                    var ultimo = periodos[0];
                    nudAnio.Value = Math.Clamp(ultimo.Anio, (int)nudAnio.Minimum, (int)nudAnio.Maximum);
                    if (ultimo.Mes >= 1 && ultimo.Mes <= 12)
                        cboMes.SelectedIndex = ultimo.Mes - 1;
                }

                nudAnio.ValueChanged += Filtro_Changed;
                cboMes.SelectedIndexChanged += Filtro_Changed;
            }
            finally
            {
                _cargandoFiltros = false;
            }

            CargarLiquidaciones();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("Error al cargar las liquidaciones.", ex);
        }
    }

    private int AnioSeleccionado => (int)nudAnio.Value;
    private int MesSeleccionado => cboMes.SelectedIndex + 1;

    private void Filtro_Changed(object? sender, EventArgs e)
    {
        if (_cargandoFiltros) return;

        try
        {
            CargarLiquidaciones();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("Error al consultar liquidaciones.", ex);
        }
    }

    private void btnConsultar_Click(object? sender, EventArgs e)
    {
        try
        {
            CargarLiquidaciones();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("Error al consultar liquidaciones.", ex);
        }
    }

    private void btnProcesar_Click(object? sender, EventArgs e)
    {
        try
        {
            var periodo = $"{cboMes.Text} {AnioSeleccionado}";
            var estado = _liquidacionService.ObtenerEstadoPeriodo(AnioSeleccionado, MesSeleccionado);

            if (estado.CantidadAsistencias == 0)
            {
                MessageBox.Show(
                    $"No se puede liquidar {periodo} porque no hay registros de asistencia importados para ese período.",
                    "Liquidación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string mensajeConfirmacion;
            MessageBoxIcon icono = MessageBoxIcon.Question;

            if (estado.EmpleadosYaLiquidados > 0)
            {
                mensajeConfirmacion =
                    $"Ya existen {estado.EmpleadosYaLiquidados} recibos en {periodo}.\n\n" +
                    $"¿Procesar únicamente los {estado.EmpleadosPendientes} empleados activos pendientes (sin duplicar los ya liquidados)?";
            }
            else
            {
                mensajeConfirmacion =
                    $"¿Procesar la liquidación de {periodo} para los {estado.EmpleadosPendientes} empleados activos?\n\n" +
                    "Una vez procesado, los recibos generados no se pueden volver a liquidar.";
            }

            var confirmacion = MessageBox.Show(
                mensajeConfirmacion,
                "Procesar liquidación",
                MessageBoxButtons.YesNo,
                icono);

            if (confirmacion != DialogResult.Yes)
                return;

            Cursor = Cursors.WaitCursor;
            Entities.Common.Result<List<Liquidacion>> resultado;
            try
            {
                resultado = _liquidacionService.ProcesarLiquidacion(AnioSeleccionado, MesSeleccionado);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (resultado.IsFailure)
            {
                MessageBox.Show(resultado.Error, "Liquidación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var liquidadas = resultado.Value!;
            MessageBox.Show(
                $"Se liquidaron {liquidadas.Count} empleados.\nTotal de sueldos netos: {liquidadas.Sum(l => l.SueldoNeto).ToString("C2", _cultura)}",
                "Liquidación procesada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            CargarLiquidaciones();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("No se pudo procesar la liquidación.", ex);
        }
    }

    private void CargarLiquidaciones()
    {
        _liquidaciones = _liquidacionService.ObtenerPorPeriodo(AnioSeleccionado, MesSeleccionado);
        var estado = _liquidacionService.ObtenerEstadoPeriodo(AnioSeleccionado, MesSeleccionado);

        _cargandoGrilla = true;
        try
        {
            // Proyectamos a un objeto "de pantalla" con columnas legibles (la entidad no se muestra tal cual)
            dgvLiquidaciones.DataSource = _liquidaciones
                .Select(l => new
                {
                    l.Id,
                    Legajo = l.Empleado?.Legajo,
                    Empleado = l.Empleado?.NombreCompleto,
                    l.SueldoBase,
                    Adicionales = l.TotalAdicionales,
                    HorasExtras = l.TotalHorasExtras,
                    Deducciones = l.TotalDeducciones,
                    Demoras = l.TotalDescuentosDemora,
                    l.SueldoNeto
                })
                .ToList();

            if (dgvLiquidaciones.Columns["Id"] is { } colId)
                colId.Visible = false;
            if (dgvLiquidaciones.Columns["SueldoBase"] is { } colBase)
                colBase.HeaderText = "Sueldo base";
            if (dgvLiquidaciones.Columns["HorasExtras"] is { } colExtras)
                colExtras.HeaderText = "Horas extras";
            if (dgvLiquidaciones.Columns["Demoras"] is { } colDemoras)
                colDemoras.HeaderText = "Desc. demoras";
            if (dgvLiquidaciones.Columns["SueldoNeto"] is { } colNeto)
            {
                colNeto.HeaderText = "Sueldo neto";
                if (_fuenteNegrita is not null)
                    colNeto.DefaultCellStyle.Font = _fuenteNegrita;
            }

            FormatearMoneda(dgvLiquidaciones, "SueldoBase", "Adicionales", "HorasExtras", "Deducciones", "Demoras", "SueldoNeto");
        }
        finally
        {
            _cargandoGrilla = false;
        }

        if (estado.EsPeriodoFuturo)
        {
            lblResumen.Text = $"{cboMes.Text} {AnioSeleccionado}: período futuro (no habilitado para liquidar).";
            btnProcesar.Text = "Procesar liquidación";
            btnProcesar.Enabled = false;
        }
        else if (_liquidaciones.Count == 0 && estado.CantidadAsistencias == 0)
        {
            lblResumen.Text = $"{cboMes.Text} {AnioSeleccionado}: sin registros de asistencia importados. Importá primero el Excel en Asistencia.";
            btnProcesar.Text = "Procesar liquidación";
            btnProcesar.Enabled = false;
        }
        else if (_liquidaciones.Count == 0)
        {
            lblResumen.Text = $"{cboMes.Text} {AnioSeleccionado}: período sin liquidar ({estado.EmpleadosPendientes} empleados activos, {estado.CantidadAsistencias} registros de asistencia).";
            btnProcesar.Text = "Procesar liquidación";
            btnProcesar.Enabled = estado.EmpleadosPendientes > 0;
        }
        else if (estado.EmpleadosPendientes > 0 && estado.CantidadAsistencias > 0)
        {
            lblResumen.Text = $"{cboMes.Text} {AnioSeleccionado}: {_liquidaciones.Count} recibos ({estado.EmpleadosPendientes} pendientes)   |   Total sueldos netos: {_liquidaciones.Sum(l => l.SueldoNeto).ToString("C2", _cultura)}";
            btnProcesar.Text = $"Liquidar pendientes ({estado.EmpleadosPendientes})";
            btnProcesar.Enabled = true;
        }
        else
        {
            lblResumen.Text = $"{cboMes.Text} {AnioSeleccionado}: {_liquidaciones.Count} recibos   |   Total sueldos netos: {_liquidaciones.Sum(l => l.SueldoNeto).ToString("C2", _cultura)}";
            btnProcesar.Text = "Procesar liquidación";
            btnProcesar.Enabled = false;
        }

        MostrarDetalleSeleccionado();
    }

    private void dgvLiquidaciones_SelectionChanged(object? sender, EventArgs e)
    {
        if (_cargandoGrilla) return;
        MostrarDetalleSeleccionado();
    }

    private void MostrarDetalleSeleccionado()
    {
        var liquidacion = dgvLiquidaciones.CurrentRow?.Cells["Id"].Value is int id
            ? _liquidaciones.FirstOrDefault(l => l.Id == id)
            : null;

        if (liquidacion is null)
        {
            lblDetalle.Text = "Detalle del recibo";
            dgvDetalle.DataSource = null;
            return;
        }

        lblDetalle.Text = $"Detalle del recibo: {liquidacion.Empleado?.NombreCompleto}";

        dgvDetalle.DataSource = liquidacion.Detalles
            .OrderBy(d => d.Tipo)
            .Select(d => new
            {
                Tipo = NombreTipo(d.Tipo),
                Concepto = d.Descripcion,
                d.Cantidad,
                // En la base el Monto siempre es positivo; el signo lo da el Tipo. Acá lo mostramos con signo para leer el recibo.
                Importe = EsDescuento(d.Tipo) ? -d.Monto : d.Monto
            })
            .ToList();

        FormatearMoneda(dgvDetalle, "Importe");
        if (dgvDetalle.Columns["Cantidad"] is { } colCantidad)
            colCantidad.DefaultCellStyle.Format = "N2";
    }

    private void FormatearMoneda(DataGridView grilla, params string[] columnas)
    {
        foreach (var nombre in columnas)
        {
            if (grilla.Columns[nombre] is { } columna)
            {
                columna.DefaultCellStyle.Format = "C2";
                columna.DefaultCellStyle.FormatProvider = _cultura;
                columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }
    }

    private static bool EsDescuento(TipoDetalleLiquidacion tipo)
        => tipo is TipoDetalleLiquidacion.Deduccion or TipoDetalleLiquidacion.DescuentoDemora;

    private static string NombreTipo(TipoDetalleLiquidacion tipo) => tipo switch
    {
        TipoDetalleLiquidacion.SueldoBase => "Sueldo base",
        TipoDetalleLiquidacion.Adicional => "Adicional",
        TipoDetalleLiquidacion.HoraExtra50 => "Horas extras 50%",
        TipoDetalleLiquidacion.HoraExtra100 => "Horas extras 100%",
        TipoDetalleLiquidacion.Deduccion => "Deducción",
        TipoDetalleLiquidacion.DescuentoDemora => "Descuento por demora",
        _ => tipo.ToString()
    };

    private static void MostrarErrorInfraestructura(string contexto, Exception ex)
    {
        MessageBox.Show(
            $"{contexto}\n\nDetalle: {ex.GetBaseException().Message}",
            "Error inesperado",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
