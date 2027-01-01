using System.ComponentModel.DataAnnotations;
namespace PlayboxAPI.DTOs;

public class SigninDTO
{
    [Required]
    public string NombreUsuario { get; set; }
    
    [Required]
    [EmailAddress]
    public string Correo { get; set; }
    
    [Required]
    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos {1} Caracteres")]
    public string Contrasena { get; set; }
}