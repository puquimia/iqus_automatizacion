using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALAR.TEST.Models.Empleado
{
    public class Usuario
    {
        public int ModoAutenticacion { get; set; }
        public string Codigo { get; set; }
        public string Contrasena { get; set; }
        public string EnviarUsuarioContrasenaxCorreo { get; set; }
    }
}
