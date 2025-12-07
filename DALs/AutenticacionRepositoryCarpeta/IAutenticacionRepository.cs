using Mini_API_de_Tareas_con_JWT.Models;

namespace Mini_API_de_Tareas_con_JWT.DALs.AutenticacionRepositoryCarpeta
{
    public interface IAutenticacionRepository
    {
        public Task<Usuario?> ObtenerUsuarioPorEmail(string email);
        public Task<Usuario> RegistrarUsuario(Usuario usuario);
    }
}
