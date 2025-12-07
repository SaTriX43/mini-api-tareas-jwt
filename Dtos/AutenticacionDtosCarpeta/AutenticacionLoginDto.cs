using System.ComponentModel.DataAnnotations;

namespace Mini_API_de_Tareas_con_JWT.Dtos.AutenticacionDtosCarpeta
{
    public class AutenticacionLoginDto
    {
        [Required(ErrorMessage = "El email es obligatorio.")]
        [EmailAddress(ErrorMessage = "El email es inválido.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        public string Password { get; set; }
    }

}
