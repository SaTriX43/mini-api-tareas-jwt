using System.ComponentModel.DataAnnotations;

namespace Mini_API_de_Tareas_con_JWT.Dtos.TareaDtosCarpeta
{
    public class TareaActualizarDto
    {
        [Required(ErrorMessage ="El titulo es requerido")]
        [MaxLength(50, ErrorMessage = "El titulo no puede tener mas de 50 caracteres")]
        public string Titulo { get; set; }
        public string? Descripcion { get; set; }
        public bool Marcada { get; set; } = false;
    }
}
