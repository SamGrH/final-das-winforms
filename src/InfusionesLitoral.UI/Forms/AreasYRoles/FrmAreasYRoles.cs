using InfusionesLitoral.BLL.Services;
using InfusionesLitoral.Entities.Common;
using InfusionesLitoral.Entities.DTOs;

namespace InfusionesLitoral.UI.Forms.AreasYRoles;

public partial class FrmAreasYRoles : Form
{
    private readonly AreaService _areaService = new();
    private readonly RolService _rolService = new();

    private int? _areaEditandoId;
    private int? _rolEditandoId;
    private AreaDto? _areaSeleccionada;
    private bool _cargandoAreas;
    private bool _cargandoRoles;

    public FrmAreasYRoles()
    {
        InitializeComponent();
    }

    private void FrmAreasYRoles_Load(object? sender, EventArgs e)
    {
        try
        {
            CargarAreas();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("Error al cargar áreas y roles.", ex);
        }
    }

    private void CargarAreas()
    {
        _cargandoAreas = true;
        try
        {
            var areas = _areaService.ObtenerDtos(soloActivas: false);
            dgvAreas.DataSource = areas;
            ConfigurarColumnasAreas();
        }
        finally
        {
            _cargandoAreas = false;
        }

        _areaSeleccionada = null;
        LimpiarFormularioArea();
        LimpiarRoles();
    }

    private void ConfigurarColumnasAreas()
    {
        if (dgvAreas.Columns[nameof(AreaDto.Id)] is { } colId)
            colId.Visible = false;

        if (dgvAreas.Columns[nameof(AreaDto.Activo)] is { } colActivo)
            colActivo.Visible = false;

        if (dgvAreas.Columns[nameof(AreaDto.Estado)] is { } colEstado)
        {
            colEstado.Width = 80;
            colEstado.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        }
    }

    private void dgvAreas_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (_cargandoAreas || e.RowIndex < 0) return;
        if (dgvAreas.Rows[e.RowIndex].DataBoundItem is not AreaDto area) return;

        _areaSeleccionada = area;
        _areaEditandoId = area.Id;
        txtNombreArea.Text = area.Nombre;
        chkAreaActivo.Checked = area.Activo;
        lblAreaSeleccionada.Text = area.Nombre;

        btnGuardarArea.Text = "Guardar cambios";
        btnNuevaArea.Text = "Cancelar";
        btnBajaArea.Enabled = area.Activo;

        try
        {
            CargarRolesDelArea(area.Id);
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("Error al cargar los roles del área.", ex);
        }
    }

    private void CargarRolesDelArea(int areaId)
    {
        _cargandoRoles = true;
        try
        {
            var roles = _rolService.ObtenerDtosPorAreaId(areaId, soloActivos: false);
            dgvRoles.DataSource = roles;
            ConfigurarColumnasRoles();
        }
        finally
        {
            _cargandoRoles = false;
        }

        LimpiarFormularioRol();
    }

    private void ConfigurarColumnasRoles()
    {
        if (dgvRoles.Columns[nameof(RolDto.Id)] is { } colId)
            colId.Visible = false;

        if (dgvRoles.Columns[nameof(RolDto.AreaId)] is { } colAreaId)
            colAreaId.Visible = false;

        if (dgvRoles.Columns[nameof(RolDto.AreaNombre)] is { } colAreaNombre)
            colAreaNombre.Visible = false;

        if (dgvRoles.Columns[nameof(RolDto.Activo)] is { } colActivo)
            colActivo.Visible = false;

        if (dgvRoles.Columns[nameof(RolDto.SueldoBase)] is { } colSueldo)
        {
            colSueldo.HeaderText = "Sueldo Base";
            colSueldo.DefaultCellStyle.Format = "C2";
            colSueldo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        if (dgvRoles.Columns[nameof(RolDto.Estado)] is { } colEstado)
        {
            colEstado.Width = 80;
            colEstado.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        }
    }

    private void dgvRoles_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (_cargandoRoles || e.RowIndex < 0) return;
        if (dgvRoles.Rows[e.RowIndex].DataBoundItem is not RolDto rol) return;

        _rolEditandoId = rol.Id;
        txtNombreRol.Text = rol.Nombre;
        nudSueldoBase.Value = Math.Clamp(rol.SueldoBase, nudSueldoBase.Minimum, nudSueldoBase.Maximum);
        chkRolActivo.Checked = rol.Activo;

        btnGuardarRol.Text = "Guardar cambios";
        btnNuevoRol.Text = "Cancelar";
        btnBajaRol.Enabled = rol.Activo;
    }

    private void LimpiarFormularioArea()
    {
        _areaEditandoId = null;
        txtNombreArea.Clear();
        chkAreaActivo.Checked = true;

        btnGuardarArea.Text = "Crear";
        btnNuevaArea.Text = "Limpiar";
        btnBajaArea.Enabled = false;

        dgvAreas.ClearSelection();
        if (dgvAreas.CurrentCell is not null)
            dgvAreas.CurrentCell = null;

        txtNombreArea.Focus();
    }

    private void LimpiarFormularioRol()
    {
        _rolEditandoId = null;
        txtNombreRol.Clear();
        nudSueldoBase.Value = 0m;
        chkRolActivo.Checked = true;

        btnGuardarRol.Text = "Crear";
        btnNuevoRol.Text = "Limpiar";
        btnBajaRol.Enabled = false;

        dgvRoles.ClearSelection();
        if (dgvRoles.CurrentCell is not null)
            dgvRoles.CurrentCell = null;

        txtNombreRol.Focus();
    }

    private void LimpiarRoles()
    {
        dgvRoles.DataSource = null;
        lblAreaSeleccionada.Text = "(Ninguna)";
        LimpiarFormularioRol();
    }

    private void btnNuevaArea_Click(object? sender, EventArgs e)
    {
        _areaSeleccionada = null;
        LimpiarFormularioArea();
        LimpiarRoles();
    }

    private void btnGuardarArea_Click(object? sender, EventArgs e)
    {
        try
        {
            var area = new AreaDto
            {
                Id = _areaEditandoId ?? 0,
                Nombre = txtNombreArea.Text,
                Activo = chkAreaActivo.Checked
            };

            if (_areaEditandoId.HasValue)
            {
                var res = _areaService.Actualizar(area);
                if (res.IsFailure)
                {
                    MostrarErrorNegocio(res.Error);
                    return;
                }
            }
            else
            {
                Result<AreaDto> res = _areaService.Crear(area);
                if (res.IsFailure || res.Value is null)
                {
                    MostrarErrorNegocio(res.Error);
                    return;
                }
            }

            CargarAreas();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("No se pudo guardar el área.", ex);
        }
    }

    private void btnBajaArea_Click(object? sender, EventArgs e)
    {
        if (!_areaEditandoId.HasValue)
        {
            MostrarErrorNegocio("Seleccioná un área para dar de baja.");
            return;
        }

        var confirmar = MessageBox.Show(
            $"¿Dar de baja el área '{txtNombreArea.Text}'?",
            "Confirmar baja lógica",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmar != DialogResult.Yes) return;

        try
        {
            var res = _areaService.Eliminar(_areaEditandoId.Value);
            if (res.IsFailure)
            {
                MostrarErrorNegocio(res.Error);
                return;
            }

            CargarAreas();
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("No se pudo dar de baja el área.", ex);
        }
    }

    private void btnNuevoRol_Click(object? sender, EventArgs e)
    {
        if (_areaSeleccionada is null)
        {
            MostrarErrorNegocio("Seleccioná primero un área.");
            return;
        }

        LimpiarFormularioRol();
    }

    private void btnGuardarRol_Click(object? sender, EventArgs e)
    {
        if (_areaSeleccionada is null)
        {
            MostrarErrorNegocio("Seleccioná primero un área.");
            return;
        }

        try
        {
            var rol = new RolDto
            {
                Id = _rolEditandoId ?? 0,
                AreaId = _areaSeleccionada.Id,
                Nombre = txtNombreRol.Text,
                SueldoBase = nudSueldoBase.Value,
                Activo = chkRolActivo.Checked
            };

            if (_rolEditandoId.HasValue)
            {
                var res = _rolService.Actualizar(rol);
                if (res.IsFailure)
                {
                    MostrarErrorNegocio(res.Error);
                    return;
                }
            }
            else
            {
                Result<RolDto> res = _rolService.Crear(rol);
                if (res.IsFailure || res.Value is null)
                {
                    MostrarErrorNegocio(res.Error);
                    return;
                }
            }

            CargarRolesDelArea(_areaSeleccionada.Id);
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("No se pudo guardar el rol.", ex);
        }
    }

    private void btnBajaRol_Click(object? sender, EventArgs e)
    {
        if (_areaSeleccionada is null || !_rolEditandoId.HasValue)
        {
            MostrarErrorNegocio("Seleccioná un rol para dar de baja.");
            return;
        }

        var confirmar = MessageBox.Show(
            $"¿Dar de baja el rol '{txtNombreRol.Text}'?",
            "Confirmar baja lógica",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmar != DialogResult.Yes) return;

        try
        {
            var res = _rolService.Eliminar(_rolEditandoId.Value);
            if (res.IsFailure)
            {
                MostrarErrorNegocio(res.Error);
                return;
            }

            CargarRolesDelArea(_areaSeleccionada.Id);
        }
        catch (Exception ex)
        {
            MostrarErrorInfraestructura("No se pudo dar de baja el rol.", ex);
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
