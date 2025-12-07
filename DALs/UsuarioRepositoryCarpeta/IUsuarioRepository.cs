using Mini_API_de_Tareas_con_JWT.Models;

namespace Mini_API_de_Tareas_con_JWT.DALs.UsuarioRepositoryCarpeta
{
    public interface IUsuarioRepository
    {

        public Task<Usuario?> ObtenerUsuarioPorId(int userId);
    }
}
