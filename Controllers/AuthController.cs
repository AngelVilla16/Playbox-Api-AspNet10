using Microsoft.AspNetCore.Mvc;
using PlayboxAPI.DTOs;
using PlayboxAPI.Repositories;
using PlayboxAPI.Entity;
using Microsoft.AspNetCore.Identity;
namespace PlayboxAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController:ControllerBase
{
    private readonly IRepositoryUsuarios repositoryUsuarios;
    private readonly IPasswordHasher<Usuario> passwordHasher;

    public AuthController(IRepositoryUsuarios repositoryUsuarios, IPasswordHasher<Usuario> passwordHasher)
    {
        this.repositoryUsuarios = repositoryUsuarios;
        this.passwordHasher = passwordHasher;
    }
    [HttpPost("login")]
    public async Task<ActionResult> Login(LoginDTO loginDto)
    {
        var usuario = await repositoryUsuarios.ObtenerUsuario(loginDto.Correo);
        if (usuario == null)
        {
            return NotFound();
        }
        
        return Ok();
    }

    [HttpPost("registro")]
    public async Task<ActionResult> Signin(SigninDTO signinDto)
    {
        if (await repositoryUsuarios.ObtenerUsuario(signinDto.Correo) != null)
        {
            return Conflict("El correo ya esta en uso");
        }
        var usuario = new Usuario
        {
            Nombre = signinDto.NombreUsuario,
            Correo = signinDto.Correo,
            ContrasenaHash = string.Empty
        };

        usuario.ContrasenaHash = passwordHasher.HashPassword(usuario, signinDto.Contrasena);
        await repositoryUsuarios.GuardarUsuario(usuario);
        return Ok("Usuario registrado con exito!");
    }
    
}