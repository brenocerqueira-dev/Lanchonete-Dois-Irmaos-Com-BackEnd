using System.ComponentModel.DataAnnotations;

namespace Lanchonete.API.DTOs;

public class ProdutoCreateDto
{
    [Required(ErrorMessage = "O nome do produto é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(255, ErrorMessage = "A descrição pode ter no máximo 255 caracteres.")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "A categoria é obrigatória.")]
    [StringLength(50, ErrorMessage = "A categoria pode ter no máximo 50 caracteres.")]
    public string Categoria { get; set; } = string.Empty;

    [Range(0.01, 99999.99, ErrorMessage = "O preço deve ser maior que zero.")]
    public decimal Preco { get; set; }

    [Range(0, 100000, ErrorMessage = "O estoque não pode ser negativo.")]
    public int Estoque { get; set; }
}

public class ProdutoUpdateDto : ProdutoCreateDto
{
    public bool Ativo { get; set; } = true;
}

public class ProdutoResponseDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
    public bool Ativo { get; set; }
    public DateTime DataCadastro { get; set; }
}