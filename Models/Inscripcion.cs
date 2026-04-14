using Microsoft.AspNetCore.Mvc;

namespace ControlEscolar.Models
{
    public class Inscripcion
    {
        public int id_inscripcion { get; set; }
        public int id_alumno_fk { get; set; }
        public int id_grupo_fk { get; set; }
        public DateTime fecha_inscripcion { get; set; }

        public string nombre_alumno { get; set; }
        public string nombre_grupo { get; set; }
    }
}
