using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Lanchonete.API.DTOs;
using Lanchonete.API.Models;
using Lanchonete.API.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Lanchonete.API.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IConfiguration _configuration;
    private readonly PasswordHasher<Usuario> _passwordHasher = new();

    public AuthService(IUsuarioRepository usuarioRepository, IConfiguration configuration)
    {
        _usuarioRepository = usuarioRepository;
        _configuration = configuration;
    }

    public async Task<(bool Sucesso, string? Erro, AuthResponseDto? Dados)> RegistrarAsync(RegisterDto dto)
    {
        var existente = await _usuarioRepository.GetByEmailAsync(dto.Email);
        if (existente is not null)
            return (false, "Já existe um usuário cadastrado com este e-mail.", null);

        var usuario = new Usuario
        {
            Nome = dto.Nome.Trim(),
            Email = dto.Email.Trim().ToLower(),
            Perfil = dto.Perfil
        };

        usuario.SenhaHash = _passwordHasher.HashPassword(usuario, dto.Senha);

        await _usuarioRepository.CreateAsync(usuario);
        return (true, null, GerarToken(usuario));
    }

    public async Task<(bool Sucesso, string? Erro, AuthResponseDto? Dados)> LoginAsync(LoginDto dto)
    {
        var usuario = await _usuarioRepository.GetByEmailAsync(dto.Email);
        if (usuario is null)
            return (false, "E-mail ou senha inválidos.", null);

        var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.SenhaHash, dto.Senha);
        if (resultado == PasswordVerificationResult.Failed)
            return (false, "E-mail ou senha inválidos.", null);

        return (true, null, GerarToken(usuario));
    }

    private AuthResponseDto GerarToken(Usuario usuario)
    {
        var key = _configuration["Jwt:Key"]!;
        var issuer = _configuration["Jwt:Issuer"]!;
        var audience = _configuration["Jwt:Audience"]!;

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Perfil)
        };

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        var expiraEm = DateTime.UtcNow.AddHours(4);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiraEm,
            signingCredentials: credentials
        );

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiraEm = expiraEm,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Perfil = usuario.Perfil
        };
    }
    public async Task<(bool Sucesso, string? Erro, int StatusCode)> RemoverUsuarioAsync(int id, int idUsuarioLogado)
    {
        if (id == idUsuarioLogado)
            return (false, "Você não pode excluir o próprio usuário logado.", 400);

        var usuario = await _usuarioRepository.GetByIdAsync(id);
        if (usuario is null)
            return (false, $"Usuário com ID {id} não encontrado.", 404);

        await _usuarioRepository.DeleteAsync(usuario);
        return (true, null, 204);
    }
    public async Task<IEnumerable<UsuarioResponseDto>> ListarUsuariosAsync()
    {
        var usuarios = await _usuarioRepository.GetAllAsync();

        return usuarios.Select(u => new UsuarioResponseDto
        {
            Id = u.Id,
            Nome = u.Nome,
            Email = u.Email,
            Perfil = u.Perfil
        });

    }
    public async Task<(bool Sucesso, string? Erro, int StatusCode, UsuarioResponseDto? Dados)> AtualizarPerfilAsync(int id, AtualizarPerfilDto dto, int idUsuarioLogado)
    {
        if (id == idUsuarioLogado)
            return (false, "Você não pode alterar o próprio perfil.", 400, null);

        var usuario = await _usuarioRepository.GetByIdAsync(id);
        if (usuario is null)
            return (false, $"Usuário com ID {id} não encontrado.", 404, null);

        usuario.Perfil = dto.Perfil;
        await _usuarioRepository.UpdateAsync(usuario);

        var dados = new UsuarioResponseDto
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Perfil = usuario.Perfil
        };

        return (true, null, 200, dados);
    }
}