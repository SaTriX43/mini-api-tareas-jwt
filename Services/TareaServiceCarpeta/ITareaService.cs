using Mini_API_de_Tareas_con_JWT.Dtos.TareaDtosCarpeta;
using Mini_API_de_Tareas_con_JWT.Shared;

namespace Mini_API_de_Tareas_con_JWT.Services.TareaServiceCarpeta
{
    public interface ITareaService
    {
        public Task<Result<TareaDto>> CrearTarea(int userId, TareaCrearDto tareaCrear);
        public Task<Result<List<TareaDto>>> ObtenerTareas(int userId, string rol);
        public Task<Result<TareaDto>> ActualizarTarea(TareaActualizarDto tareaActualizar,int tareaId,int userId, string rol);
        public Task<Result> EliminarTarea(int tareaId, int userId, string rol);
    }
}
