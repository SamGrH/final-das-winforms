using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.DAL.Interfaces;

public interface IAsistenciaRepository
{
    List<RegistroAsistencia> ObtenerPorPeriodo(int anio, int mes, int? empleadoId = null);
    List<(int Anio, int Mes)> ObtenerPeriodosConDatos(int? empleadoId = null);
    bool ExisteRegistro(int empleadoId, DateTime fecha);
    List<RegistroAsistencia> ObtenerPorFecha(DateTime fecha);
    void GuardarImportacion(List<Empleado> empleadosNuevos, List<RegistroAsistencia> registros);
    void ActualizarCalculos(List<RegistroAsistencia> registros);
}