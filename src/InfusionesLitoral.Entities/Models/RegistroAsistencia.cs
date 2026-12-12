using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfusionesLitoral.Entities.Models
{
    public class RegistroAsistencia
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraEntrada { get; set; }
        public TimeSpan HoraSalida { get; set; }
        public int MinutosDemora { get; set; }
        public decimal HorasExtras { get; set; }

        public Empleado? Empleado { get; set; }
    }
}
