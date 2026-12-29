using Microsoft.AspNetCore.Mvc;
using PlayboxAPI.DTOs;
namespace PlayboxAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController:ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult> Login(LoginDTO loginDto)
    {
        return Ok();
    }

    [HttpPost("signin")]
    public async Task<ActionResult> Signin()
    {
        return Ok();
    }
    
}