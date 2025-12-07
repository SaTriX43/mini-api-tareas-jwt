using Microsoft.Extensions.Configuration.UserSecrets;
using Mini_API_de_Tareas_con_JWT.DALs.TareaRepositoryCarpeta;
using Mini_API_de_Tareas_con_JWT.DALs.UsuarioRepositoryCarpeta;
using Mini_API_de_Tareas_con_JWT.Dtos.TareaDtosCarpeta;
using Mini_API_de_Tareas_con_JWT.Models;
using Mini_API_de_Tareas_con_JWT.Shared;

namespace Mini_API_de_Tareas_con_JWT.Services.TareaServiceCarpeta
{
    public class TareaService : ITareaService
    {
        private readonly ITareaRepository _tareaRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public TareaService(ITareaRepository tareaRepository, IUsuarioRepository usuarioRepository) { 
            _tareaRepository = tareaRepository;
            _usuarioRepository = usuarioRepository;
        }

        public async Task<Result<TareaDto>> CrearTarea(int userId, TareaCrearDto tareaCrear)
        {
            var usuarioExiste = await _usuarioRepository.ObtenerUsuarioPorId(userId);

            if (usuarioExiste == null) {
                return Result<TareaDto>.Failure($"Su usuario con id = {userId} no existe");
            }

            var tareaModel = new Tarea
            {
                Titulo = tareaCrear.Titulo,
                Descripcion = tareaCrear.Descripcion,
                UsuarioId = userId
            };

            var tareaCreadaModel = await _tareaRepository.CrearTarea(tareaModel);

            if (tareaCreadaModel == null) {
                return Result<TareaDto>.Failure("No se pudo crear su tarea");
            }

            var tareaCreadaDto = new TareaDto
            {
                Titulo = tareaCreadaModel.Titulo,
                Descripcion = tareaCreadaModel.Descripcion,
                Id = tareaCreadaModel.Id,
                Marcada = tareaCreadaModel.Marcada
            };

            return Result<TareaDto>.Success(tareaCreadaDto);
        }

        public async Task<Result<List<TareaDto>>> ObtenerTareas(int userId, string rol)
        {
            var usuarioEncontrado = await _usuarioRepository.ObtenerUsuarioPorId(userId);

            if (usuarioEncontrado == null) {
                return Result<List<TareaDto>>.Failure("El usuario no existe");
            }

            var tareas = new List<Tarea>();

            if(rol == "Admin")
            {
                tareas = await _tareaRepository.ObtenerTodasLasTareas();
            }else
            {
                tareas = await _tareaRepository.ObtenerTareasUsuarioId(userId);
            }

            var tareasDto = tareas.Select(t => new TareaDto
            {
                Id = t.Id,
                Descripcion=t.Descripcion,
                Marcada=t.Marcada,
                Titulo = t.Titulo,
            }).ToList();

            return Result<List<TareaDto>>.Success(tareasDto);
        }

        public async Task<Result<TareaDto>> ActualizarTarea(TareaActualizarDto tareaActualizar,int tareaId, int userId, string rol)
        {
            var usuarioEncontrado = await _usuarioRepository.ObtenerUsuarioPorId(userId);

            if (usuarioEncontrado == null)
            {
                return Result<TareaDto>.Failure("El usuario no existe");
            }

            var tareaActualizada = new Tarea();
            var tareaModelo = new Tarea()
            {
                Titulo = tareaActualizar.Titulo,
                Descripcion = tareaActualizar.Descripcion,
                Marcada = tareaActualizar.Marcada,
            };

            if(usuarioEncontrado.Id == userId || rol == "Admin")
            {

                tareaActualizada = await _tareaRepository.ActualizarTarea(tareaModelo,tareaId);

            }else
            {
                return Result<TareaDto>.Failure("No tiene permisos para realizar esta acción");
            }

            if(tareaActualizada == null)
            {
                return Result<TareaDto>.Failure($"No se econtro la tarea con id = {tareaId}");
            }

            var tareaActualizadaDto = new TareaDto
            {
                Titulo = tareaActualizada.Titulo,
                Descripcion = tareaActualizada.Descripcion,
                Marcada = tareaActualizada.Marcada,
                Id = tareaId
            };

            return Result<TareaDto>.Success(tareaActualizadaDto);

        }

        public async Task<Result> EliminarTarea(int tareaId, int userId, string rol)
        {
            var usuarioEncontrado = await _usuarioRepository.ObtenerUsuarioPorId(userId);

            if(usuarioEncontrado == null)
            {
                return Result.Failure("Su usuario no existe");
            }

            var tareaExiste = await _tareaRepository.ObtenerTareaPorId(tareaId);

            if(tareaExiste == null)
            {
                return Result.Failure($"Su tarea con id = {tareaId} no existe");
            }

            if(usuarioEncontrado.Id == userId || rol == "Admin")
            {

                 await _tareaRepository.EliminarTarea(tareaId);

            }else
            {
                return Result.Failure("No tiene permisos para realizar esta acción");
            }

            return Result.Success();
        }
    }
}
