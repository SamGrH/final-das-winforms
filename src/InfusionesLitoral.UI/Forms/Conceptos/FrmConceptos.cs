using InfusionesLitoral.BLL.Services;
using InfusionesLitoral.Entities.Common;
using InfusionesLitoral.Entities.Enums;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.UI.Forms.Conceptos;

public partial class FrmConceptos : Form
{
    private readonly ConceptoService _conceptoService = new();
    private readonly FeriadoService _feriadoService = new();

    // 0 = estamos dando de alta uno nuevo; > 0 = estamos editando ese Id
    private int _conceptoIdSeleccionado;
    private int _feriadoIdSeleccionado;

    public FrmConceptos()
    {
        InitializeComponent();
    }

    private void FrmConceptos_Load(object? sender, EventArgs e)
    {
        cboTipo.DataSource = Enum.GetValues<TipoConcepto>();
        cboTipoCalculo.DataSource = Enum.GetValues<TipoCalculoConcepto>();

        CargarConceptos();
        CargarFeriados();
    }

    // ───────────── CONCEPTOS ─────────────

    private void CargarConceptos()
    {
        dgvConceptos.DataSource = _conceptoService.ObtenerTodos();

        if (dgvConceptos.Columns["Id"] is { } colId)
            colId.Visible = false;
        if (dgvConceptos.Columns["TipoCalculo"] is { } colCalculo)
            colCalculo.HeaderText = "Cálculo";
        if (dgvConceptos.Columns["Valor"] is { } colValor)
            colValor.DefaultCellStyle.Format = "N2";

        LimpiarConcepto();
    }

    private void LimpiarConcepto()
    {
        _conceptoIdSeleccionado = 0;
        txtNombre.Clear();
        cboTipo.SelectedIndex = 0;
        cboTipoCalculo.SelectedIndex = 0;
        nudValor.Value = 0;
        chkActivo.Checked = true;
        dgvConceptos.ClearSelection();
        txtNombre.Focus();
    }

    private void dgvConceptos_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        dgvConceptos.ClearSelection();
    }

    private void dgvConceptos_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvConceptos.Rows[e.RowIndex].DataBoundItem is not ConceptoSalarial concepto) return;

        _conceptoIdSeleccionado = concepto.Id;
        txtNombre.Text = concepto.Nombre;
        cboTipo.SelectedItem = concepto.Tipo;
        cboTipoCalculo.SelectedItem = concepto.TipoCalculo;
        nudValor.Value = concepto.Valor;
        chkActivo.Checked = concepto.Activo;
    }

    private void btnNuevoConcepto_Click(object? sender, EventArgs e)
    {
        LimpiarConcepto();
    }

    private void btnGuardarConcepto_Click(object? sender, EventArgs e)
    {
        var concepto = new ConceptoSalarial
        {
            Id = _conceptoIdSeleccionado,
            Nombre = txtNombre.Text,
            Tipo = (TipoConcepto)cboTipo.SelectedItem!,
            TipoCalculo = (TipoCalculoConcepto)cboTipoCalculo.SelectedItem!,
            Valor = nudValor.Value,
            Activo = chkActivo.Checked
        };

        Result resultado = _conceptoIdSeleccionado == 0
            ? _conceptoService.Crear(concepto)
            : _conceptoService.Actualizar(concepto);

        if (resultado.IsFailure)
        {
            MessageBox.Show(resultado.Error, "Conceptos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        CargarConceptos();
        MessageBox.Show("Concepto guardado correctamente.", "Conceptos", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnBajaConcepto_Click(object? sender, EventArgs e)
    {
        if (_conceptoIdSeleccionado == 0)
        {
            MessageBox.Show("Seleccioná un concepto de la grilla.", "Conceptos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirmar = MessageBox.Show("¿Dar de baja el concepto seleccionado?", "Conceptos",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirmar != DialogResult.Yes) return;

        var resultado = _conceptoService.Eliminar(_conceptoIdSeleccionado);
        if (resultado.IsFailure)
        {
            MessageBox.Show(resultado.Error, "Conceptos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        CargarConceptos();
    }

    // ───────────── FERIADOS ─────────────

    private void CargarFeriados()
    {
        dgvFeriados.DataSource = _feriadoService.ObtenerTodos();

        if (dgvFeriados.Columns["Id"] is { } colId)
            colId.Visible = false;
        if (dgvFeriados.Columns["Fecha"] is { } colFecha)
            colFecha.DefaultCellStyle.Format = "dd/MM/yyyy";

        LimpiarFeriado();
    }

    private void LimpiarFeriado()
    {
        _feriadoIdSeleccionado = 0;
        dtpFecha.Value = DateTime.Today;
        txtDescripcion.Clear();
        dgvFeriados.ClearSelection();
    }

    private void dgvFeriados_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        dgvFeriados.ClearSelection();
    }

    private void dgvFeriados_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvFeriados.Rows[e.RowIndex].DataBoundItem is not Feriado feriado) return;

        _feriadoIdSeleccionado = feriado.Id;
        dtpFecha.Value = feriado.Fecha;
        txtDescripcion.Text = feriado.Descripcion;
    }

    private void btnNuevoFeriado_Click(object? sender, EventArgs e)
    {
        LimpiarFeriado();
    }

    private void btnGuardarFeriado_Click(object? sender, EventArgs e)
    {
        var feriado = new Feriado
        {
            Id = _feriadoIdSeleccionado,
            Fecha = dtpFecha.Value,
            Descripcion = txtDescripcion.Text
        };

        Result resultado = _feriadoIdSeleccionado == 0
            ? _feriadoService.Crear(feriado)
            : _feriadoService.Actualizar(feriado);

        if (resultado.IsFailure)
        {
            MessageBox.Show(resultado.Error, "Feriados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        CargarFeriados();
        MessageBox.Show("Feriado guardado correctamente.", "Feriados", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnEliminarFeriado_Click(object? sender, EventArgs e)
    {
        if (_feriadoIdSeleccionado == 0)
        {
            MessageBox.Show("Seleccioná un feriado de la grilla.", "Feriados", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirmar = MessageBox.Show("¿Eliminar el feriado seleccionado?", "Feriados",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirmar != DialogResult.Yes) return;

        var resultado = _feriadoService.Eliminar(_feriadoIdSeleccionado);
        if (resultado.IsFailure)
        {
            MessageBox.Show(resultado.Error, "Feriados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        CargarFeriados();
    }
}
