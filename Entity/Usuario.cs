using System.ComponentModel.DataAnnotations;
namespace PlayboxAPI.Entity;

public class Usuario
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public string Correo { get; set; }
    public string ContrasenaHash { get; set; }
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
}