using Lanchonete.API.Models;

namespace Lanchonete.API.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByEmailAsync(string email);
    Task<Usuario?> GetByIdAsync(int id);
    Task<Usuario> CreateAsync(Usuario usuario);
    Task DeleteAsync(Usuario usuario);
    Task<IEnumerable<Usuario>> GetAllAsync();
    Task UpdateAsync(Usuario usuario);
}