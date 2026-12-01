using System.ComponentModel.DataAnnotations;

namespace Lanchonete.API.Models;

public class Usuario
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string SenhaHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Perfil { get; set; } = "Atendente"; // "Admin" ou "Atendente"
}