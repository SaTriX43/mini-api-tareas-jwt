using System.ComponentModel.DataAnnotations;

namespace Mini_API_de_Tareas_con_JWT.Dtos.TareaDtosCarpeta
{
    public class TareaCrearDto
    {
        [Required]
        [MaxLength(50)]
        public string Titulo {  get; set; }

        public string? Descripcion { get; set; }
    }
}
