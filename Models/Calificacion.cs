using Microsoft.AspNetCore.Mvc;

namespace ControlEscolar.Models
{
    public class Calificacion
    {
        public int id_calificacion { get; set; }
        public int id_alumno_fk { get; set; }
        public int id_grupo_fk { get; set; }
        public decimal calificacion { get; set; }
        public DateTime fecha_registro { get; set; }

        public string nombre_alumno { get; set; }
        public string nombre_grupo { get; set; }
    }
}
