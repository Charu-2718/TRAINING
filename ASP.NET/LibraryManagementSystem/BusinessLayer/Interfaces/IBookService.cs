using Assignment2.Models;
using Assinment2.DTOs;

namespace Assignment2.Services.Interfaces
{
    public interface IBookService
    {
        Task<BookReadDto?> GetByIdAsync(int id);
        Task<IEnumerable<BookReadDto>> GetAllAsync();
        Task<Book> CreateAsync(Book book);
        Task<bool> UpdateAsync(int id, Book updated);
        Task<bool> DeleteAsync(int id);
    }
}
