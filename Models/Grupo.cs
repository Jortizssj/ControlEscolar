using Microsoft.AspNetCore.Mvc;

namespace ControlEscolar.Models
{
    public class Grupo
    {
        public int id_grupo { get; set; }
        public int id_materia_fk { get; set; }
        public int id_docente_fk { get; set; }
        public int id_ciclo_fk { get; set; }

        public string nombre_grupo { get; set; }
    }
}
