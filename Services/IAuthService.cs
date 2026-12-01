using Lanchonete.API.DTOs;

namespace Lanchonete.API.Services;

public interface IAuthService
{
    Task<(bool Sucesso, string? Erro, AuthResponseDto? Dados)> RegistrarAsync(RegisterDto dto);
    Task<(bool Sucesso, string? Erro, AuthResponseDto? Dados)> LoginAsync(LoginDto dto);
    Task<(bool Sucesso, string? Erro, int StatusCode)> RemoverUsuarioAsync(int id, int idUsuarioLogado);
    Task<IEnumerable<UsuarioResponseDto>> ListarUsuariosAsync();
    Task<(bool Sucesso, string? Erro, int StatusCode, UsuarioResponseDto? Dados)> AtualizarPerfilAsync(int id, AtualizarPerfilDto dto, int idUsuarioLogado);
}