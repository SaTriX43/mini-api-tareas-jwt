using Mini_API_de_Tareas_con_JWT.Models;

namespace Mini_API_de_Tareas_con_JWT.Services
{
    public interface IJwtService
    {
        public string GenerarToken(Usuario usuario);
    }
}
