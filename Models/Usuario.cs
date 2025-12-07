using System.ComponentModel.DataAnnotations;

namespace Mini_API_de_Tareas_con_JWT.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string PasswordHash { get; set; }
        [Required]
        public string Rol { get; set; } = "Comun";
        public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
    }
}
