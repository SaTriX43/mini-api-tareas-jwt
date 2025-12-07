using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mini_API_de_Tareas_con_JWT.Models
{
    public class Tarea
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(255)]
        public string Titulo { get; set; }
        public string? Descripcion { get; set; }
        public bool Marcada { get; set; }
        [ForeignKey("Usuario")]
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } 
    }
}
