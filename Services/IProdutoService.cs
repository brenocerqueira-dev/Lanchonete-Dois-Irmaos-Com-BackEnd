using Lanchonete.API.DTOs;

namespace Lanchonete.API.Services;

public interface IProdutoService
{
    Task<IEnumerable<ProdutoResponseDto>> ListarTodosAsync();
    Task<ProdutoResponseDto?> BuscarPorIdAsync(int id);
    Task<ProdutoResponseDto> CriarAsync(ProdutoCreateDto dto);
    Task<ProdutoResponseDto?> AtualizarAsync(int id, ProdutoUpdateDto dto);
    Task<bool> RemoverAsync(int id);
}