using Microsoft.EntityFrameworkCore;
using Mini_API_de_Tareas_con_JWT.Models;

namespace Mini_API_de_Tareas_con_JWT.DALs.UsuarioRepositoryCarpeta
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ApplicationDbContext _context;

        public UsuarioRepository(ApplicationDbContext context) { _context = context; }

        public async Task<Usuario?> ObtenerUsuarioPorId(int userId)
        {
            var usuarioEncontrado = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == userId);
            return usuarioEncontrado;
        }

    }
}
