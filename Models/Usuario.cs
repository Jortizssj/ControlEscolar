namespace ControlEscolar.Models
{
    public class Usuario
    {
        public int id_usuario { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public int id_rol_fk { get; set; }
        public int id_persona_fk { get; set; }
    }
}