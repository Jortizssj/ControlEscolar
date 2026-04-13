using Microsoft.AspNetCore.Mvc;

namespace ControlEscolar.Models
{
    public class Materia
    {
        public int id_materia { get; set; }
        public string nombre_materia { get; set; }
        public int creditos { get; set; }
    }
}
