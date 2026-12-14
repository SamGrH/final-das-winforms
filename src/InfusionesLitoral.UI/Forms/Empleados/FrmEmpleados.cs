using InfusionesLitoral.BLL.Services;
using InfusionesLitoral.Entities.Common;
using InfusionesLitoral.Entities.DTOs;

namespace InfusionesLitoral.UI.Forms.Empleados;

public partial class FrmEmpleados : Form
{
    private readonly EmpleadoService _empleadoService = new();
    private readonly AreaService _areaService = new();
    private readonly RolService _rolService = new();

    private int? _empleadoEditandoId;
    private bool _cargandoCombos;
    private bool _cargandoGrilla;

    public FrmEmpleados()
    {
        InitializeComponent();
    }

    private void FrmEmpleados_Load(object? sender, EventArgs e)
    {
        try
        {
            CargarAreasCombo();
            CargarEmpleados();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("Error al cargar empleados.", ex);
        }
    }

    private void CargarAreasCombo(int? seleccionarAreaId = null)
    {
        _cargandoCombos = true;
        try
        {
            var areas = _areaService.ObtenerDtos(soloActivas: true);
            if (seleccionarAreaId.HasValue && areas.All(a => a.Id != seleccionarAreaId.Value))
                areas = _areaService.ObtenerDtos(soloActivas: false);

            cmbArea.DataSource = null;
            cmbArea.DisplayMember = nameof(AreaDto.Nombre);
            cmbArea.ValueMember = nameof(AreaDto.Id);
            cmbArea.DataSource = areas;

            if (seleccionarAreaId.HasValue && areas.Any(a => a.Id == seleccionarAreaId.Value))
                cmbArea.SelectedValue = seleccionarAreaId.Value;
            else if (areas.Count > 0)
                cmbArea.SelectedIndex = 0;
        }
        finally
        {
            _cargandoCombos = false;
        }

        if (cmbArea.SelectedItem is AreaDto areaActual)
            CargarRolesCombo(areaActual.Id);
        else
            LimpiarRolesCombo();
    }

    private void CargarRolesCombo(int areaId, int? seleccionarRolId = null)
    {
        _cargandoCombos = true;
        try
        {
            var roles = _rolService.ObtenerDtosPorAreaId(areaId, soloActivos: true);
            if (seleccionarRolId.HasValue && roles.All(r => r.Id != seleccionarRolId.Value))
                roles = _rolService.ObtenerDtosPorAreaId(areaId, soloActivos: false);

            cmbRol.DataSource = null;
            cmbRol.DisplayMember = nameof(RolDto.Nombre);
            cmbRol.ValueMember = nameof(RolDto.Id);
            cmbRol.DataSource = roles;

            if (seleccionarRolId.HasValue && roles.Any(r => r.Id == seleccionarRolId.Value))
                cmbRol.SelectedValue = seleccionarRolId.Value;
            else if (roles.Count > 0)
                cmbRol.SelectedIndex = 0;
        }
        finally
        {
            _cargandoCombos = false;
        }

        ActualizarSueldoBaseMostrado();
    }

    private void LimpiarRolesCombo()
    {
        cmbRol.DataSource = null;
        txtSueldoBase.Text = 0m.ToString("C2");
    }

    private void ActualizarSueldoBaseMostrado()
    {
        if (cmbRol.SelectedItem is RolDto rol)
            txtSueldoBase.Text = rol.SueldoBase.ToString("C2");
        else
            txtSueldoBase.Text = 0m.ToString("C2");
    }

    private void cmbArea_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_cargandoCombos) return;

        try
        {
            if (cmbArea.SelectedItem is AreaDto area)
                CargarRolesCombo(area.Id);
            else
                LimpiarRolesCombo();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("Error al cargar los roles del área.", ex);
        }
    }

    private void cmbRol_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_cargandoCombos) return;
        ActualizarSueldoBaseMostrado();
    }

    private void CargarEmpleados()
    {
        _cargandoGrilla = true;
        try
        {
            var empleados = _empleadoService.ObtenerDtos(soloActivos: chkSoloActivos.Checked);
            dgvEmpleados.DataSource = empleados;
            ConfigurarColumnasEmpleados();
        }
        finally
        {
            _cargandoGrilla = false;
        }

        LimpiarFormulario();
    }

    private void ConfigurarColumnasEmpleados()
    {
        OcultarColumna(nameof(EmpleadoDto.Id));
        OcultarColumna(nameof(EmpleadoDto.Nombre));
        OcultarColumna(nameof(EmpleadoDto.Apellido));
        OcultarColumna(nameof(EmpleadoDto.AreaId));
        OcultarColumna(nameof(EmpleadoDto.RolId));
        OcultarColumna(nameof(EmpleadoDto.Activo));

        if (dgvEmpleados.Columns[nameof(EmpleadoDto.Legajo)] is { } colLegajo)
        {
            colLegajo.Width = 90;
            colLegajo.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        }

        if (dgvEmpleados.Columns[nameof(EmpleadoDto.Dni)] is { } colDni)
        {
            colDni.HeaderText = "DNI";
            colDni.Width = 95;
            colDni.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        }

        if (dgvEmpleados.Columns[nameof(EmpleadoDto.NombreCompleto)] is { } colNombre)
            colNombre.HeaderText = "Apellido y Nombre";

        if (dgvEmpleados.Columns[nameof(EmpleadoDto.FechaIngreso)] is { } colFecha)
        {
            colFecha.HeaderText = "Ingreso";
            colFecha.DefaultCellStyle.Format = "dd/MM/yyyy";
            colFecha.Width = 90;
            colFecha.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        }

        if (dgvEmpleados.Columns[nameof(EmpleadoDto.AreaNombre)] is { } colArea)
            colArea.HeaderText = "Área";

        if (dgvEmpleados.Columns[nameof(EmpleadoDto.RolNombre)] is { } colRol)
            colRol.HeaderText = "Rol";

        if (dgvEmpleados.Columns[nameof(EmpleadoDto.SueldoBase)] is { } colSueldo)
        {
            colSueldo.HeaderText = "Sueldo Base";
            colSueldo.DefaultCellStyle.Format = "C2";
            colSueldo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        if (dgvEmpleados.Columns[nameof(EmpleadoDto.Estado)] is { } colEstado)
        {
            colEstado.Width = 75;
            colEstado.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        }
    }

    private void OcultarColumna(string nombreColumna)
    {
        if (dgvEmpleados.Columns[nombreColumna] is { } col)
            col.Visible = false;
    }

    private void dgvEmpleados_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (_cargandoGrilla || e.RowIndex < 0) return;

        try
        {
            if (dgvEmpleados.Rows[e.RowIndex].DataBoundItem is EmpleadoDto emp)
                CargarEmpleadoEnFormulario(emp);
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("Error al cargar el empleado seleccionado.", ex);
        }
    }

    private void CargarEmpleadoEnFormulario(EmpleadoDto emp)
    {
        _empleadoEditandoId = emp.Id;
        txtLegajo.Text = emp.Legajo;
        txtLegajo.Enabled = false;

        txtDni.Text = emp.Dni;
        txtNombre.Text = emp.Nombre;
        txtApellido.Text = emp.Apellido;

        var fecha = emp.FechaIngreso == default ? DateTime.Today : emp.FechaIngreso;
        if (fecha < dtpFechaIngreso.MinDate) fecha = dtpFechaIngreso.MinDate;
        if (fecha > dtpFechaIngreso.MaxDate) fecha = dtpFechaIngreso.MaxDate;
        dtpFechaIngreso.Value = fecha;

        chkActivo.Checked = emp.Activo;

        CargarAreasCombo(emp.AreaId);
        CargarRolesCombo(emp.AreaId, emp.RolId);

        btnGuardar.Text = "Guardar cambios";
        btnNuevo.Text = "Cancelar edición";
        btnBaja.Enabled = emp.Activo;
    }

    private void LimpiarFormulario()
    {
        _empleadoEditandoId = null;
        txtLegajo.Clear();
        txtLegajo.Enabled = true;

        txtDni.Clear();
        txtNombre.Clear();
        txtApellido.Clear();
        dtpFechaIngreso.Value = DateTime.Today;
        chkActivo.Checked = true;
        CargarAreasCombo();

        btnGuardar.Text = "Crear";
        btnNuevo.Text = "Limpiar";
        btnBaja.Enabled = false;

        dgvEmpleados.ClearSelection();
        if (dgvEmpleados.CurrentCell is not null)
            dgvEmpleados.CurrentCell = null;

        txtLegajo.Focus();
    }

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        try
        {
            LimpiarFormulario();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("Error al preparar el formulario.", ex);
        }
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        try
        {
            var areaId = cmbArea.SelectedItem is AreaDto area ? area.Id : 0;
            var rolId = cmbRol.SelectedItem is RolDto rol ? rol.Id : 0;

            var dto = new EmpleadoDto
            {
                Id = _empleadoEditandoId ?? 0,
                Legajo = txtLegajo.Text,
                Dni = txtDni.Text,
                Nombre = txtNombre.Text,
                Apellido = txtApellido.Text,
                FechaIngreso = dtpFechaIngreso.Value.Date,
                AreaId = areaId,
                RolId = rolId,
                Activo = chkActivo.Checked
            };

            if (_empleadoEditandoId.HasValue)
            {
                var res = _empleadoService.Actualizar(dto);
                if (res.IsFailure)
                {
                    MostrarErrorNegocio(res.Error);
                    return;
                }
            }
            else
            {
                Result<EmpleadoDto> res = _empleadoService.Crear(dto);
                if (res.IsFailure || res.Value is null)
                {
                    MostrarErrorNegocio(res.Error);
                    return;
                }
            }

            CargarEmpleados();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("No se pudo guardar el empleado.", ex);
        }
    }

    private void btnBaja_Click(object? sender, EventArgs e)
    {
        if (!_empleadoEditandoId.HasValue)
        {
            MostrarErrorNegocio("Seleccioná un empleado para dar de baja.");
            return;
        }

        var confirmar = MessageBox.Show(
            $"¿Dar de baja al empleado '{txtApellido.Text}, {txtNombre.Text}'?",
            "Confirmar baja lógica",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmar != DialogResult.Yes) return;

        try
        {
            var res = _empleadoService.Eliminar(_empleadoEditandoId.Value);
            if (res.IsFailure)
            {
                MostrarErrorNegocio(res.Error);
                return;
            }

            CargarEmpleados();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("No se pudo dar de baja el empleado.", ex);
        }
    }

    private void chkSoloActivos_CheckedChanged(object? sender, EventArgs e)
    {
        try
        {
            CargarEmpleados();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("Error al filtrar empleados.", ex);
        }
    }

    private static void MostrarErrorNegocio(string? mensaje)
    {
        MessageBox.Show(
            mensaje ?? "Operación inválida.",
            "Validación",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    private static void MostrarErrorInfraestructura(string contexto, Exception ex)
    {
        MessageBox.Show(
            $"{contexto}\n\nDetalle: {ex.Message}",
            "Error inesperado",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
