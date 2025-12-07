using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mini_API_de_Tareas_con_JWT.Dtos.TareaDtosCarpeta;
using Mini_API_de_Tareas_con_JWT.Services.TareaServiceCarpeta;
using Mini_API_de_Tareas_con_JWT.Shared;
using System.Security.Claims;

namespace Mini_API_de_Tareas_con_JWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TareaController : ControllerBase
    {
        private readonly ITareaService _tareaService;

        public TareaController(ITareaService tareaService) {
            _tareaService = tareaService;
        }

        [Authorize]
        [HttpPost("crear-tarea")]
        public async Task<IActionResult> CrearTarea([FromBody]TareaCrearDto tareaCrear)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("No se pudo obtener el ID del usuario autenticado.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tareaCreada = await _tareaService.CrearTarea(userId, tareaCrear);

            if(tareaCreada.IsFailure)
            {
                return BadRequest(new
                {
                    success = false,
                    error = tareaCreada.Error
                });
            }

            return Ok(new
            {
                success = true,
                valor = tareaCreada.Value
            });
        }

        [Authorize]
        [HttpGet("obtener-tareas")]
        public async Task<IActionResult> ObtenerTareas()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if(!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Credenciales Invalidas");
            }

            var rol = User.FindFirst(ClaimTypes.Role)?.Value;

            Result<List<TareaDto>> tareas = await _tareaService.ObtenerTareas(userId, rol);

            if (tareas.IsFailure) {
                return BadRequest(new
                {
                    success = false,
                    error = tareas.Error
                });
            }

            return Ok(new
            {
                success = true,
                valor = tareas.Value
            });
        }

        [Authorize]
        [HttpPut("actualizar-tarea/{tareaId}")]
        public async Task<IActionResult> ActualizarTarea([FromBody] TareaActualizarDto tareaActualizar ,int tareaId)
        {
            if (!ModelState.IsValid) {
                return BadRequest(ModelState);
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Credenciales Invalidas");
            }

            var rol = User.FindFirst(ClaimTypes.Role)?.Value;

            if(tareaId <= 0)
            {
                return BadRequest("Su tareaId no puede ser menor o igual a 0");
            }

            var tareaActualizada = await _tareaService.ActualizarTarea(tareaActualizar,tareaId,userId,rol);

            if (tareaActualizada.IsFailure)
            {
                return BadRequest(new
                {
                    success = false,
                    error = tareaActualizada.Error
                });
            }

            return Ok(new
            {
                success = true,
                valor = tareaActualizada.Value
            });
        }

        [Authorize]
        [HttpDelete("eliminar-tarea/{tareaId}")]
        public async Task<IActionResult> EliminarTarea(int tareaId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("Credenciales Invalidas");
            }

            var rol = User.FindFirst(ClaimTypes.Role)?.Value;

            if (tareaId <= 0)
            {
                return BadRequest("Su tareaId no puede ser menor o igual a 0");
            }

            var tareaEliminada = await _tareaService.EliminarTarea(tareaId, userId, rol);

            if (tareaEliminada.IsFailure)
            {
                return BadRequest(new
                {
                    success = false,
                    error = tareaEliminada.Error
                });
            }

            return NoContent();
        }
    }
}
