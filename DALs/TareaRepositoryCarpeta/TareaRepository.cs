using Microsoft.EntityFrameworkCore;
using Mini_API_de_Tareas_con_JWT.Dtos.TareaDtosCarpeta;
using Mini_API_de_Tareas_con_JWT.Models;

namespace Mini_API_de_Tareas_con_JWT.DALs.TareaRepositoryCarpeta
{
    public class TareaRepository : ITareaRepository
    {
        private readonly ApplicationDbContext _context;

        public TareaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Tarea> CrearTarea(Tarea tarea)
        {
            _context.Tareas.Add(tarea);
            await _context.SaveChangesAsync();
            return tarea;
        }

        public async Task<List<Tarea>> ObtenerTodasLasTareas()
        {
            var tareas = await _context.Tareas.ToListAsync();
            return tareas;
        }
        public async Task<List<Tarea>> ObtenerTareasUsuarioId(int userId)
        {
            var tareas = await _context.Tareas
                .Where(t => t.UsuarioId == userId)
                .ToListAsync();

            return tareas;
        }
        public async Task<Tarea?> ObtenerTareaPorId(int tareaId)
        {
            var tarea = await _context.Tareas.FirstOrDefaultAsync(t => t.Id == tareaId);
            return tarea;
        }
        public async Task<Tarea?> ActualizarTarea(Tarea tarea,int tareaId)
        {
            var tareaEncontrada = await _context.Tareas.FirstOrDefaultAsync(t => t.Id == tareaId);

            tareaEncontrada.Titulo = tarea.Titulo;
            tareaEncontrada.Descripcion = tarea.Descripcion;
            tareaEncontrada.Marcada = tarea.Marcada;

            await _context.SaveChangesAsync();

            return tareaEncontrada;
        }
        public async Task EliminarTarea(int tareaId)
        {
            var tareaEncontrada = await _context.Tareas.FirstOrDefaultAsync(t => t.Id == tareaId);
            _context.Tareas.Remove(tareaEncontrada);
            await _context.SaveChangesAsync();
        }
    }
}
