using System;
using System.ComponentModel.DataAnnotations;
    

namespace ControlEscolar.Models
{
    public class Alumno
    {
        public int id_alumno { get; set; }
        public string nombre { get; set; }
        public string apellido_paterno { get; set; }
        public string apellido_materno { get; set; }
        public DateTime fecha_nacimiento { get; set; }
        public string email { get; set; }
        public string direccion { get; set; }
        public string telefono { get; set; }
    }
}
