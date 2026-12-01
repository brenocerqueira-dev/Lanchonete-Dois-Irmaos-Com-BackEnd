using Lanchonete.API.DTOs;
using Lanchonete.API.Models;
using Lanchonete.API.Repositories;

namespace Lanchonete.API.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _repository;

    public ProdutoService(IProdutoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProdutoResponseDto>> ListarTodosAsync()
    {
        var produtos = await _repository.GetAllAsync();
        return produtos.Select(MapToResponse);
    }

    public async Task<ProdutoResponseDto?> BuscarPorIdAsync(int id)
    {
        var produto = await _repository.GetByIdAsync(id);
        return produto is null ? null : MapToResponse(produto);
    }

    public async Task<ProdutoResponseDto> CriarAsync(ProdutoCreateDto dto)
    {
        var produto = new Produto
        {
            Nome = dto.Nome.Trim(),
            Descricao = dto.Descricao?.Trim(),
            Categoria = dto.Categoria.Trim(),
            Preco = dto.Preco,
            Estoque = dto.Estoque,
            Ativo = true,
            DataCadastro = DateTime.UtcNow
        };

        var criado = await _repository.CreateAsync(produto);
        return MapToResponse(criado);
    }

    public async Task<ProdutoResponseDto?> AtualizarAsync(int id, ProdutoUpdateDto dto)
    {
        var produto = await _repository.GetByIdAsync(id);
        if (produto is null) return null;

        produto.Nome = dto.Nome.Trim();
        produto.Descricao = dto.Descricao?.Trim();
        produto.Categoria = dto.Categoria.Trim();
        produto.Preco = dto.Preco;
        produto.Estoque = dto.Estoque;
        produto.Ativo = dto.Ativo;

        await _repository.UpdateAsync(produto);
        return MapToResponse(produto);
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var produto = await _repository.GetByIdAsync(id);
        if (produto is null) return false;

        await _repository.DeleteAsync(produto);
        return true;
    }

    private static ProdutoResponseDto MapToResponse(Produto p) => new()
    {
        Id = p.Id,
        Nome = p.Nome,
        Descricao = p.Descricao,
        Categoria = p.Categoria,
        Preco = p.Preco,
        Estoque = p.Estoque,
        Ativo = p.Ativo,
        DataCadastro = p.DataCadastro
    };
}