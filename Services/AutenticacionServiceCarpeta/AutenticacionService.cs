using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Mini_API_de_Tareas_con_JWT.DALs.AutenticacionRepositoryCarpeta;
using Mini_API_de_Tareas_con_JWT.Dtos.AutenticacionDtosCarpeta;
using Mini_API_de_Tareas_con_JWT.Dtos.UsuarioDtosCarpeta;
using Mini_API_de_Tareas_con_JWT.Models;
using Mini_API_de_Tareas_con_JWT.Shared;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Mini_API_de_Tareas_con_JWT.Services.AutenticacionServiceCarpeta
{
    public class AutenticacionService : IAutenticacionService 
    {
        private readonly IAutenticacionRepository _usuarioRepository;
        private readonly IJwtService _jwtService;

        public AutenticacionService(IAutenticacionRepository usuarioRepositoy, IJwtService jwtService)
        {
            _usuarioRepository = usuarioRepositoy;
            _jwtService = jwtService;
        }

        public async Task<Result<RespuestaAutenticadoDto>> RegistrarUsuario(AutenticacionRegistrarDto usuarioRegistro)
        {
            var emailNormalizado = usuarioRegistro.Email.Trim().ToLower();
            var usuarioEncontradoEmail = await _usuarioRepository.ObtenerUsuarioPorEmail(emailNormalizado);

            if(usuarioEncontradoEmail != null)
            {
                return Result<RespuestaAutenticadoDto>.Failure($"Ya existe un usuario con email = {usuarioRegistro.Email}");
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(usuarioRegistro.Password);

            var usuarioModel = new Usuario
            {
                Email = emailNormalizado,
                Nombre = usuarioRegistro.Nombre,
                PasswordHash = passwordHash,
            };

            var usuarioRegistradoModel = await _usuarioRepository.RegistrarUsuario(usuarioModel);

            if( usuarioRegistradoModel == null )
            {
                return Result<RespuestaAutenticadoDto>.Failure($"No se pude registrar su usuario");
            }

            var usuarioRegistradoDto = new UsuarioDto
            {
                Id = usuarioRegistradoModel.Id,
                Email = usuarioRegistradoModel.Email,
                Nombre = usuarioRegistradoModel.Nombre,
                Rol = "Comun"
            };

            var token = _jwtService.GenerarToken(usuarioRegistradoModel);

            return Result<RespuestaAutenticadoDto>.Success( new RespuestaAutenticadoDto
            {
                UsuarioDtos = usuarioRegistradoDto,
                Token = token,
                TiempoExpiracion = 30
            });
        }

        public async Task<Result<RespuestaAutenticadoDto>> LogearUsuario(AutenticacionLoginDto usuarioLogin)
        {
            var emailNormalizado = usuarioLogin.Email.Trim().ToLower();
            var usuarioEncontrado = await _usuarioRepository.ObtenerUsuarioPorEmail(emailNormalizado);

            if(usuarioEncontrado == null )
            {
                return Result<RespuestaAutenticadoDto>.Failure("Credenciales Incorrectas");
            }

            var passwordValido = BCrypt.Net.BCrypt.Verify(usuarioLogin.Password, usuarioEncontrado.PasswordHash);

            if(!passwordValido)
            {
                return Result<RespuestaAutenticadoDto>.Failure("Credenciales Incorrectas");
            }

            var usuarioEncontradoDto = new UsuarioDto
            {
                Email = usuarioEncontrado.Email,
                Id = usuarioEncontrado.Id,
                Nombre = usuarioEncontrado.Nombre,
                Rol = usuarioEncontrado.Rol
            };

            var token =  _jwtService.GenerarToken(usuarioEncontrado);

            return Result<RespuestaAutenticadoDto>.Success(new RespuestaAutenticadoDto
            {
                Token = token,
                UsuarioDtos = usuarioEncontradoDto,
                TiempoExpiracion = 30
            });
            
        }
       
    }
}
