using System.ComponentModel.DataAnnotations;
namespace PlayboxAPI.DTOs;

public class LoginDTO
{
    [Required]
    [EmailAddress (ErrorMessage= "Se requiere un correo electronico")]
    public required string Correo { get; set; }
    [Required]
    [MinLength(6, ErrorMessage = "La contraseña debe tener al menos {1} Caracteres")]
    public required string Contrasena { get; set; }
}