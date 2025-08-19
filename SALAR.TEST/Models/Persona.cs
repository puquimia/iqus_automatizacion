using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALAR.TEST.Models.Empleado
{
    public class Persona
    {
        public int Id { get; set; }
        public int IdEmpresa { get; set; }
        public string PrimerNombre { get; set; }
        public string? SegundoNombre { get; set; }
        public string? TercerNombre { get; set; }
        public string ApellidoPaterno { get; set; }
        public string? ApellidoMaterno { get; set; }
        public string? ApellidoCasada { get; set; }
        public string NombreCompleto { get; set; }
        public string NombreCompleto2 { get; set; }
        public string DocumentoIdentidad { get; set; }
        public string CodigoExtensionDocumentoIdentidad { get; set; }
        public int IdTipoDocumentoIdentidad { get; set; }
        public string? AdicionalSegip { get; set; }
        public DateTime? VencimientoDocumento { get; set; }
        public string DocumentoIdentidadCaja { get; set; }
        public string CodigoExtensionDocumentoIdentidadCaja { get; set; }
        public int IdTipoDocumentoIdentidadCaja { get; set; }
        public string? AdicionalSegipCaja { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string? NombrePadre { get; set; }
        public string? NombreMadre { get; set; }
        public int IdPaisNacionalidad { get; set; }
        public string NacionalidadBoliviana { get; set; }
        public string? LugarNacimiento { get; set; }
        public string Sexo { get; set; }
        public int EstadoCivil { get; set; }
        public string? LicenciaConducir { get; set; }
        public DateTime? VencimientoLicencia { get; set; }
        public string? Telefonos { get; set; }
        public string? TelefonoMovil { get; set; }
        public string? ContactoEmergencia { get; set; }
        public string? TelefonoEmergencia { get; set; }
        public string? RelacionEmergencia { get; set; }
        public string? DireccionEmergencia { get; set; }
        public int IdCiudad { get; set; }
        public string? Direccion { get; set; }
        public decimal? DomicilioLatitud { get; set; }
        public decimal? DomicilioLongitud { get; set; }
        public string? Zona { get; set; }
        public string? ProfesionOficio { get; set; }
        public string? MatriculaProfesional { get; set; }
        public string? ViviendaPropia { get; set; }
        public string? VehiculoPropio { get; set; }
        public string? Correo { get; set; }
        public int? TipoSangre { get; set; }
        public int? FactorSangre { get; set; }
        public byte[] Fotografia { get; set; }
        public string? ExtensionFotografia { get; set; }
        public string? Conyuge { get; set; }
        public string? LugarTrabajoConyuge { get; set; }
        public DateTime? FechaNacimientoConyuge { get; set; }
        public string? TelefonoConyuge { get; set; }
        public string? DocumentoIdentidadConyuge { get; set; }
        public string UsuMod { get; set; }
    }
}
