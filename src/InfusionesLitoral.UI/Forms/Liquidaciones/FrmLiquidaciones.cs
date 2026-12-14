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

    public FrmLiquidaciones()
    {
        InitializeComponent();
    }

    private void FrmLiquidaciones_Load(object? sender, EventArgs e)
    {
        for (int mes = 1; mes <= 12; mes++)
            cboMes.Items.Add(_cultura.TextInfo.ToTitleCase(_cultura.DateTimeFormat.GetMonthName(mes)));

        // Por defecto se propone el mes anterior: es el último período cerrado que se puede liquidar
        var mesAnterior = DateTime.Today.AddMonths(-1);
        nudAnio.Value = mesAnterior.Year;
        cboMes.SelectedIndex = mesAnterior.Month - 1;

        CargarLiquidaciones();
    }

    private int AnioSeleccionado => (int)nudAnio.Value;
    private int MesSeleccionado => cboMes.SelectedIndex + 1;

    private void btnConsultar_Click(object? sender, EventArgs e)
    {
        CargarLiquidaciones();
    }

    private void btnProcesar_Click(object? sender, EventArgs e)
    {
        var periodo = $"{cboMes.Text} {AnioSeleccionado}";
        var confirmacion = MessageBox.Show(
            $"¿Procesar la liquidación de {periodo} para todos los empleados activos?\n\nUna vez procesado, el período no se puede volver a liquidar.",
            "Procesar liquidación",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmacion != DialogResult.Yes)
            return;

        Cursor = Cursors.WaitCursor;
        var resultado = _liquidacionService.ProcesarLiquidacion(AnioSeleccionado, MesSeleccionado);
        Cursor = Cursors.Default;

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

    private void CargarLiquidaciones()
    {
        _liquidaciones = _liquidacionService.ObtenerPorPeriodo(AnioSeleccionado, MesSeleccionado);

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
            colNeto.DefaultCellStyle.Font = new Font(dgvLiquidaciones.Font, FontStyle.Bold);
        }

        FormatearMoneda(dgvLiquidaciones, "SueldoBase", "Adicionales", "HorasExtras", "Deducciones", "Demoras", "SueldoNeto");

        lblResumen.Text = _liquidaciones.Count == 0
            ? $"{cboMes.Text} {AnioSeleccionado}: período sin liquidar. Usá \"Procesar liquidación\"."
            : $"{cboMes.Text} {AnioSeleccionado}: {_liquidaciones.Count} recibos   |   Total sueldos netos: {_liquidaciones.Sum(l => l.SueldoNeto).ToString("C2", _cultura)}";

        btnProcesar.Enabled = _liquidaciones.Count == 0;
        MostrarDetalleSeleccionado();
    }

    private void dgvLiquidaciones_SelectionChanged(object? sender, EventArgs e)
    {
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
}
