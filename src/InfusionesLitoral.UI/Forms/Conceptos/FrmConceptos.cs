using System.Globalization;
using InfusionesLitoral.BLL.Services;
using InfusionesLitoral.Entities.Common;
using InfusionesLitoral.Entities.Enums;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.UI.Forms.Conceptos;

public partial class FrmConceptos : Form
{
    private static readonly CultureInfo CulturaAr = new("es-AR");

    private readonly ConceptoService _conceptoService = new();
    private readonly FeriadoService _feriadoService = new();

    private int _conceptoIdSeleccionado;
    private int _feriadoIdSeleccionado;

    public FrmConceptos()
    {
        InitializeComponent();
    }

    private void FrmConceptos_Load(object? sender, EventArgs e)
    {
        try
        {
            cboTipo.DataSource = Enum.GetValues<TipoConcepto>();
            cboTipoCalculo.DataSource = Enum.GetValues<TipoCalculoConcepto>();
            cboTipoCalculo.SelectedIndexChanged += cboTipoCalculo_SelectedIndexChanged;

            ActualizarEtiquetaValor();
            CargarConceptos();
            CargarFeriados();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("Error al cargar conceptos salariales y feriados.", ex);
        }
    }

    private void cboTipoCalculo_SelectedIndexChanged(object? sender, EventArgs e)
        => ActualizarEtiquetaValor();

    private void ActualizarEtiquetaValor()
    {
        if (cboTipoCalculo.SelectedItem is TipoCalculoConcepto calculo && calculo == TipoCalculoConcepto.Porcentaje)
            lblValor.Text = "Porcentaje (%):";
        else
            lblValor.Text = "Monto ($):";
    }

    // ───────────── CONCEPTOS ─────────────

    private void CargarConceptos()
    {
        var conceptos = _conceptoService.ObtenerTodos();
        var vista = conceptos.Select(c => new
        {
            c.Id,
            c.Nombre,
            c.Tipo,
            Calculo = c.TipoCalculo,
            Valor = c.TipoCalculo == TipoCalculoConcepto.Porcentaje
                ? $"{c.Valor.ToString("N2", CulturaAr)} %"
                : c.Valor.ToString("C2", CulturaAr),
            Estado = c.Activo ? "Activo" : "Inactivo",
            Entidad = c
        }).ToList();

        dgvConceptos.DataSource = vista;

        if (dgvConceptos.Columns["Id"] is { } colId)
            colId.Visible = false;
        if (dgvConceptos.Columns["Calculo"] is { } colCalculo)
            colCalculo.HeaderText = "Cálculo";
        if (dgvConceptos.Columns["Valor"] is { } colValor)
            colValor.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        if (dgvConceptos.Columns["Entidad"] is { } colEntidad)
            colEntidad.Visible = false;

        LimpiarConcepto();
    }

    private void LimpiarConcepto()
    {
        _conceptoIdSeleccionado = 0;
        txtNombre.Clear();
        if (cboTipo.Items.Count > 0) cboTipo.SelectedIndex = 0;
        if (cboTipoCalculo.Items.Count > 0) cboTipoCalculo.SelectedIndex = 0;
        nudValor.Value = 0;
        chkActivo.Checked = true;
        ActualizarEtiquetaValor();

        btnGuardarConcepto.Text = "Crear";
        btnNuevoConcepto.Text = "Limpiar";
        btnBajaConcepto.Enabled = false;

        dgvConceptos.ClearSelection();
        if (dgvConceptos.CurrentCell is not null)
            dgvConceptos.CurrentCell = null;

        txtNombre.Focus();
    }

    private void dgvConceptos_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        dgvConceptos.ClearSelection();
    }

    private void dgvConceptos_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvConceptos.Rows[e.RowIndex].Cells["Entidad"].Value is not ConceptoSalarial concepto) return;

        _conceptoIdSeleccionado = concepto.Id;
        txtNombre.Text = concepto.Nombre;
        cboTipo.SelectedItem = concepto.Tipo;
        cboTipoCalculo.SelectedItem = concepto.TipoCalculo;
        nudValor.Value = Math.Clamp(concepto.Valor, nudValor.Minimum, nudValor.Maximum);
        chkActivo.Checked = concepto.Activo;
        ActualizarEtiquetaValor();

        btnGuardarConcepto.Text = "Guardar cambios";
        btnNuevoConcepto.Text = "Cancelar";
        btnBajaConcepto.Enabled = concepto.Activo;
    }

    private void btnNuevoConcepto_Click(object? sender, EventArgs e)
    {
        LimpiarConcepto();
    }

    private void btnGuardarConcepto_Click(object? sender, EventArgs e)
    {
        try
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
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("No se pudo guardar el concepto.", ex);
        }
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

        try
        {
            var resultado = _conceptoService.Eliminar(_conceptoIdSeleccionado);
            if (resultado.IsFailure)
            {
                MessageBox.Show(resultado.Error, "Conceptos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CargarConceptos();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("No se pudo dar de baja el concepto.", ex);
        }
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

        btnGuardarFeriado.Text = "Crear";
        btnNuevoFeriado.Text = "Limpiar";
        btnEliminarFeriado.Enabled = false;

        dgvFeriados.ClearSelection();
        if (dgvFeriados.CurrentCell is not null)
            dgvFeriados.CurrentCell = null;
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

        btnGuardarFeriado.Text = "Guardar cambios";
        btnNuevoFeriado.Text = "Cancelar";
        btnEliminarFeriado.Enabled = true;
    }

    private void btnNuevoFeriado_Click(object? sender, EventArgs e)
    {
        LimpiarFeriado();
    }

    private void btnGuardarFeriado_Click(object? sender, EventArgs e)
    {
        try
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
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("No se pudo guardar el feriado.", ex);
        }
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

        try
        {
            var resultado = _feriadoService.Eliminar(_feriadoIdSeleccionado);
            if (resultado.IsFailure)
            {
                MessageBox.Show(resultado.Error, "Feriados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CargarFeriados();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("No se pudo eliminar el feriado.", ex);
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
