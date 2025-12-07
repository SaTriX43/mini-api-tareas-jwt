using Mini_API_de_Tareas_con_JWT.Dtos.UsuarioDtosCarpeta;

namespace Mini_API_de_Tareas_con_JWT.Dtos.AutenticacionDtosCarpeta
{
    public class RespuestaAutenticadoDto
    {
        public UsuarioDto UsuarioDtos {  get; set; }
        public string Token { get; set; }
        public int TiempoExpiracion { get; set; }
    }
}
