using System;
using System.ComponentModel.DataAnnotations;

namespace ControlEscolar.Models
{
    public class Alumno
    {
        public int id_alumno { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string nombre { get; set; }

        [Required(ErrorMessage = "El apellido paterno es obligatorio")]
        public string apellido_paterno { get; set; }

        [Required(ErrorMessage = "El apellido materno es obligatorio")]
        public string apellido_materno { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime fecha_nacimiento { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Correo inválido")]
        public string email { get; set; }

        public string direccion { get; set; }

        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "El teléfono debe tener 10 dígitos")]
        public string telefono { get; set; }
    }
}