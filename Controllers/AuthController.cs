using Microsoft.AspNetCore.Mvc;
using PlayboxAPI.DTOs;
using PlayboxAPI.Repositories;
using PlayboxAPI.Entity;
namespace PlayboxAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController:ControllerBase
{
    private readonly IRepositoryUsuarios repositoryUsuarios;

    public AuthController(IRepositoryUsuarios repositoryUsuarios)
    {
        this.repositoryUsuarios = repositoryUsuarios;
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

    [HttpPost("signin")]
    public async Task<ActionResult> Signin(SigninDTO signinDto)
    {
        var usuario = new Usuario
        {
            Nombre = signinDto.NombreUsuario,
            Correo = signinDto.Correo,
            ContrasenaHash = signinDto.Contrasena
        };
        await repositoryUsuarios.GuardarUsuario(usuario);
        return Ok();
    }
    
}