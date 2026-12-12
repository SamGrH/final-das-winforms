using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfusionesLitoral.Entities.DTOs
{
    public class ImportacionResultado
    {
        public int EmpleadosCreados { get; set; }
        public int EmpleadosExistentes { get; set; }
        public int RegistrosImportados { get; set; }
        public int RegistrosDuplicadosOmitidos { get; set; }
        public List<string> Advertencias { get; set; } = new();
    }
}
