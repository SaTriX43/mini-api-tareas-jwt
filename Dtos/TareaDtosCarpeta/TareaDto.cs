using Mini_API_de_Tareas_con_JWT.Dtos.UsuarioDtosCarpeta;

namespace Mini_API_de_Tareas_con_JWT.Dtos.TareaDtosCarpeta
{
    public class TareaDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string? Descripcion { get; set; }
        public bool Marcada { get; set; }
    }
}
