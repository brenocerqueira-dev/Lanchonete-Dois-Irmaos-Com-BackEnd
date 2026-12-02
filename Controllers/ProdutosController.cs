using Lanchonete.API.DTOs;
using Lanchonete.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Lanchonete.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _service;

    public ProdutosController(IProdutoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProdutoResponseDto>>> GetAll()
    {
        var produtos = await _service.ListarTodosAsync();
        return Ok(produtos); // 200 OK
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProdutoResponseDto>> GetById(int id)
    {
        var produto = await _service.BuscarPorIdAsync(id);
        if (produto is null)
            return NotFound(new { mensagem = $"Produto com ID {id} não encontrado." }); // 404 não encontrado

        return Ok(produto); // 200 OK
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProdutoResponseDto>> Create([FromBody] ProdutoCreateDto dto)
    {
        var criado = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = criado.Id }, criado); // 201 = criado
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProdutoResponseDto>> Update(int id, [FromBody] ProdutoUpdateDto dto)
    {
        var atualizado = await _service.AtualizarAsync(id, dto);
        if (atualizado is null)
            return NotFound(new { mensagem = $"Produto com ID {id} não encontrado." }); // 404 não encontrado

        return Ok(atualizado); // 200 OK
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var removido = await _service.RemoverAsync(id);
        if (!removido)
            return NotFound(new { mensagem = $"Produto com ID {id} não encontrado." }); // 404 não encontrado

        return NoContent(); // 204 não há conteúdo, indicando que a exclusão foi bem-sucedida
    }
}