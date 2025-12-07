using Mini_API_de_Tareas_con_JWT.Dtos.TareaDtosCarpeta;
using Mini_API_de_Tareas_con_JWT.Models;

namespace Mini_API_de_Tareas_con_JWT.Dtos.UsuarioDtosCarpeta
{
    public class UsuarioDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
    }
}
