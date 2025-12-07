using Mini_API_de_Tareas_con_JWT.Models;

namespace Mini_API_de_Tareas_con_JWT.DALs.TareaRepositoryCarpeta
{
    public interface ITareaRepository
    {
        public Task<Tarea> CrearTarea(Tarea tarea);
        public Task<List<Tarea>> ObtenerTodasLasTareas();
        public Task<List<Tarea>> ObtenerTareasUsuarioId(int userId);
        public Task<Tarea?> ObtenerTareaPorId(int tareaId);
        public Task<Tarea?> ActualizarTarea(Tarea tarea,int tareaId);
        public Task EliminarTarea(int tareaId);
    }
}
