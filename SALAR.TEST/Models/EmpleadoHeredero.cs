using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALAR.TEST.Models.Empleado
{
    public class EmpleadoHeredero
    {
        public string Nombre { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string Relacion { get; set; }
        public string NumeroDocumento { get; set; }
        public int IdTipoDocumentoIdentidad { get; set; }
        public decimal ParticipacionPorcentual { get; set; }
        public string Sexo { get; set; }
    }
}
