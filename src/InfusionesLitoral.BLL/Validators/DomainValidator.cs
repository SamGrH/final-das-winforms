using InfusionesLitoral.Entities.Common;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.BLL.Validators;

public static class DomainValidator
{
    public static Result ValidarArea(Area? area)
    {
        if (area is null)
            return Result.Fail("El área es obligatoria.");

        if (string.IsNullOrWhiteSpace(area.Nombre))
            return Result.Fail("El nombre del área es obligatorio.");

        if (area.Nombre.Trim().Length > 100)
            return Result.Fail("El nombre del área no puede superar los 100 caracteres.");

        return Result.Ok();
    }

    public static Result ValidarRol(Rol? rol, Area? area)
    {
        if (rol is null)
            return Result.Fail("El rol es obligatorio.");

        if (rol.AreaId <= 0 || area is null)
            return Result.Fail("Debe seleccionar un área válida.");

        if (!area.Activo && rol.Activo)
            return Result.Fail("No se puede asignar un rol activo a un área inactiva.");

        if (string.IsNullOrWhiteSpace(rol.Nombre))
            return Result.Fail("El nombre del rol es obligatorio.");

        if (rol.Nombre.Trim().Length > 100)
            return Result.Fail("El nombre del rol no puede superar los 100 caracteres.");

        if (rol.SueldoBase <= 0)
            return Result.Fail("El sueldo base debe ser mayor a cero.");

        return Result.Ok();
    }

    public static Result ValidarEmpleado(Empleado? empleado, Area? area, Rol? rol)
    {
        if (empleado is null)
            return Result.Fail("El empleado es obligatorio.");

        if (string.IsNullOrWhiteSpace(empleado.Legajo))
            return Result.Fail("El legajo es obligatorio.");

        if (empleado.Legajo.Trim().Length > 20)
            return Result.Fail("El legajo no puede superar los 20 caracteres.");

        if (string.IsNullOrWhiteSpace(empleado.Dni))
            return Result.Fail("El DNI es obligatorio.");

        var dniLimpio = empleado.Dni.Trim();
        if (dniLimpio.Length < 7 || dniLimpio.Length > 20 || !dniLimpio.All(char.IsDigit))
            return Result.Fail("El DNI debe contener solo números (sin puntos ni guiones, mínimo 7 dígitos).");

        if (string.IsNullOrWhiteSpace(empleado.Nombre))
            return Result.Fail("El nombre es obligatorio.");

        if (empleado.Nombre.Trim().Length > 100)
            return Result.Fail("El nombre no puede superar los 100 caracteres.");

        if (string.IsNullOrWhiteSpace(empleado.Apellido))
            return Result.Fail("El apellido es obligatorio.");

        if (empleado.Apellido.Trim().Length > 100)
            return Result.Fail("El apellido no puede superar los 100 caracteres.");

        if (empleado.FechaIngreso == default)
            return Result.Fail("La fecha de ingreso es obligatoria.");

        var fechaMinima = new DateTime(1950, 1, 1);
        if (empleado.FechaIngreso.Date < fechaMinima || empleado.FechaIngreso.Date > DateTime.Today)
            return Result.Fail("La fecha de ingreso debe estar entre 01/01/1950 y la fecha actual.");

        if (empleado.AreaId <= 0 || area is null)
            return Result.Fail("Debe seleccionar un área válida.");

        if (!area.Activo && empleado.Activo)
            return Result.Fail("No se puede asignar un empleado activo a un área inactiva.");

        if (empleado.RolId <= 0 || rol is null)
            return Result.Fail("Debe seleccionar un rol válido.");

        if (!rol.Activo && empleado.Activo)
            return Result.Fail("No se puede asignar un empleado activo a un rol inactivo.");

        if (rol.AreaId != empleado.AreaId)
            return Result.Fail("El rol seleccionado no pertenece al área del empleado.");

        return Result.Ok();
    }
}
