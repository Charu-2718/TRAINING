using Assignment2.Models;

public interface IAuthorService
{
    Task<Author?> GetByIdAsync(int id);
    Task<IEnumerable<Author>> GetAllAsync();
    Task<Author> CreateAsync(Author author);
    Task<Author> UpdateAsync(int id, Author updated);
    Task<bool> DeleteAsync(int id);
}
