using Microsoft.EntityFrameworkCore;
using Mini_API_de_Tareas_con_JWT.Models;

namespace Mini_API_de_Tareas_con_JWT.DALs.AutenticacionRepositoryCarpeta
{
    public class AutenticacionRepository : IAutenticacionRepository
    {
        private readonly ApplicationDbContext _context;

        public AutenticacionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> ObtenerUsuarioPorEmail(string email)
        {
            var usuarioEncontrado = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

            return usuarioEncontrado;
        }

        public async Task<Usuario> RegistrarUsuario(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return usuario;
        }
    }
}
