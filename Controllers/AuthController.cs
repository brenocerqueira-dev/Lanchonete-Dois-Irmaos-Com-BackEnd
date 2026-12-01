using Lanchonete.API.DTOs;
using Lanchonete.API.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
namespace Lanchonete.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("registrar")]
    public async Task<ActionResult<AuthResponseDto>> Registrar([FromBody] RegisterDto dto)
    {
        var (sucesso, erro, dados) = await _authService.RegistrarAsync(dto);
        if (!sucesso)
            return Conflict(new { mensagem = erro }); 

        return Created(string.Empty, dados); 
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
    {
        var (sucesso, erro, dados) = await _authService.LoginAsync(dto);
        if (!sucesso)
            return Unauthorized(new { mensagem = erro }); // 401 não autorizado

        return Ok(dados); // 200 OK
    }

    [HttpDelete("usuarios/{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RemoverUsuario(int id)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int.TryParse(userIdClaim, out var idUsuarioLogado);

        var (sucesso, erro, statusCode) = await _authService.RemoverUsuarioAsync(id, idUsuarioLogado);

        if (!sucesso)
            return StatusCode(statusCode, new { mensagem = erro });

        return NoContent(); // 204 não há conteúdo, indicando que a exclusão foi bem-sucedida
    }
    [HttpGet("usuarios")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<UsuarioResponseDto>>> ListarUsuarios()
    {
        var usuarios = await _authService.ListarUsuariosAsync();
        return Ok(usuarios);
    }
    
    [HttpPut("usuarios/{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UsuarioResponseDto>> AtualizarPerfil(int id, [FromBody] AtualizarPerfilDto dto)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int.TryParse(userIdClaim, out var idUsuarioLogado);

        var (sucesso, erro, statusCode, dados) = await _authService.AtualizarPerfilAsync(id, dto, idUsuarioLogado);

        if (!sucesso)
            return StatusCode(statusCode, new { mensagem = erro });

        return Ok(dados);
    }
}