using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mini_API_de_Tareas_con_JWT.Dtos.AutenticacionDtosCarpeta;
using Mini_API_de_Tareas_con_JWT.Services.AutenticacionServiceCarpeta;

namespace Mini_API_de_Tareas_con_JWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutenticacionController : ControllerBase
    {
        private readonly IAutenticacionService _usuarioService;

        public AutenticacionController(IAutenticacionService usuarioService) { 
            _usuarioService = usuarioService;   
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegistrarUsuario([FromBody] AutenticacionRegistrarDto usuarioRegistro)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuarioRegistrado = await _usuarioService.RegistrarUsuario(usuarioRegistro);

            if(usuarioRegistrado.IsFailure)
            {
                return BadRequest(new
                {
                    success = false,
                    error = usuarioRegistrado.Error
                });
            }

            return Ok(new
            {
                success = true,
                usuario = usuarioRegistrado.Value.UsuarioDtos,
                token = usuarioRegistrado.Value.Token,
                tiempoExpiracionMinutos = usuarioRegistrado.Value.TiempoExpiracion
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> LogearUsuario([FromBody] AutenticacionLoginDto usuarioLogin )
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuarioLogeado = await _usuarioService.LogearUsuario(usuarioLogin);

            if(usuarioLogeado.IsFailure)
            {
                return Unauthorized(new
                {
                    success = false,
                    error = usuarioLogeado.Error
                });
            }

            return Ok(new
            {
                success = true,
                usuario = usuarioLogeado.Value.UsuarioDtos,
                token = usuarioLogeado.Value.Token,
                tiempoExpiracionMinutos = usuarioLogeado.Value.TiempoExpiracion
            });
        }
    }
}
