using System.ComponentModel.DataAnnotations;
namespace PlayboxAPI.DTOs;

public class LoginDTO
{
    [Required]
    [EmailAddress (ErrorMessage= "Se requiere un correo electronico")]
    public  string Correo { get; set; }
    [Required]
    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos {1} Caracteres")]
    public  string Contrasena { get; set; }
}