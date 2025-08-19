using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALAR.TEST.Models.Empleado
{
    public class Colaborador
    {
        public Persona Persona { get; set; }
        public Empleado Empleado { get; set; }
        public List<EmpleadoCentroCosto> EmpleadoCentroCosto { get; set; }
        public List<EmpleadoUnidadNegocio> EmpleadoUnidadNegocio { get; set; }
        public List<EmpleadoDivision> EmpleadoDivision { get; set; }
        public List<EmpleadoHeredero> EmpleadoHeredero { get; set; }
        public Usuario Usuario { get; set; }
        public List<EmpleadoDatoPersonalizado> EmpleadoDatoPersonalizado { get; set; }
    }
}
