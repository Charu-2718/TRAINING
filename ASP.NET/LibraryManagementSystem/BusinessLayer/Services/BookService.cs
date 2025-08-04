using Assignment2.Data;
using Assignment2.Models;
using Assignment2.Services.Interfaces;
using Assinment2.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Assignment2.Services
{
    public class BookService : IBookService
    {
        private readonly ApplicationDbContext _db;
        public BookService(ApplicationDbContext db) => _db = db;

        public async Task<BookReadDto?> GetByIdAsync(int id)
        {
            return await _db.Books
                .Include(b => b.Author)
                .Where(b => b.Id == id)
                .Select(b => new BookReadDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Isbn = b.Isbn,
                    Pages = b.Pages,
                    PublishedDate = b.PublishedDate,
                    Price = b.Price,
                    IsAvailable = b.IsAvailable,
                    Author = new AuthorSummaryDto
                    {
                        Id = b.Author.Id,
                        FirstName = b.Author.FirstName,
                        LastName = b.Author.LastName
                    }
                })
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<BookReadDto>> GetAllAsync()
        {
            return await _db.Books
                .Include(b => b.Author)
                .Select(b => new BookReadDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Isbn = b.Isbn,
                    Pages = b.Pages,
                    PublishedDate = b.PublishedDate,
                    Price = b.Price,
                    IsAvailable = b.IsAvailable,
                    Author = new AuthorSummaryDto
                    {
                        Id = b.Author.Id,
                        FirstName = b.Author.FirstName,
                        LastName = b.Author.LastName
                    }
                })
                .ToListAsync();
        }

        public async Task<Book> CreateAsync(Book book)
        {
            var authorExists = await _db.Authors.AnyAsync(a => a.Id == book.AuthorId);
            if (!authorExists)
                throw new InvalidOperationException($"Author with Id {book.AuthorId} does not exist.");

            book.Author = null!; // prevent unintended insert
            _db.Books.Add(book);
            await _db.SaveChangesAsync();
            await _db.Entry(book).Reference(b => b.Author).LoadAsync();
            return book;
        }

        public async Task<bool> UpdateAsync(int id, Book updated)
        {
            if (id != updated.Id)
                throw new ArgumentException("ID mismatch.", nameof(id));

            var existing = await _db.Books.FindAsync(id);
            if (existing == null)
                return false;

            if (existing.AuthorId != updated.AuthorId)
            {
                var authorExists = await _db.Authors.AnyAsync(a => a.Id == updated.AuthorId);
                if (!authorExists)
                    throw new InvalidOperationException($"Author with Id {updated.AuthorId} does not exist.");
            }

            existing.Title = updated.Title;
            existing.Isbn = updated.Isbn;
            existing.Pages = updated.Pages;
            existing.PublishedDate = updated.PublishedDate;
            existing.Price = updated.Price;
            existing.IsAvailable = updated.IsAvailable;
            existing.AuthorId = updated.AuthorId;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var book = await _db.Books.FindAsync(id);
            if (book == null)
                return false;

            _db.Books.Remove(book);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
