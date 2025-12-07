using Mini_API_de_Tareas_con_JWT.Dtos.AutenticacionDtosCarpeta;
using Mini_API_de_Tareas_con_JWT.Shared;

namespace Mini_API_de_Tareas_con_JWT.Services.AutenticacionServiceCarpeta
{
    public interface IAutenticacionService
    {
        public Task<Result<RespuestaAutenticadoDto>> RegistrarUsuario(AutenticacionRegistrarDto usuarioRegistro);
        public Task<Result<RespuestaAutenticadoDto>> LogearUsuario(AutenticacionLoginDto usuarioLogin);
    }
}
