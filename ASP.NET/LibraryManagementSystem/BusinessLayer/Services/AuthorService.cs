using Assignment2.Data;
using Assignment2.Models;
using Microsoft.EntityFrameworkCore;

public class AuthorService : IAuthorService
{
    private readonly ApplicationDbContext _db;
    public AuthorService(ApplicationDbContext db) => _db = db;

    public async Task<Author?> GetByIdAsync(int id)
    {
        return await _db.Authors
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<IEnumerable<Author>> GetAllAsync()
    {
        return await _db.Authors.Include(a => a.Books).ToListAsync();
    }

    public async Task<Author> CreateAsync(Author author)
    {
        _db.Authors.Add(author);
        await _db.SaveChangesAsync();
        return author;
    }

    public async Task<Author> UpdateAsync(int id, Author updated)
    {
        //if (id != updated.Id)
        //    throw new ArgumentException("ID mismatch.", nameof(id));

        var existing = await _db.Authors.FindAsync(id);
        if (existing == null)
            return null;

        existing.FirstName = updated.FirstName;
        existing.LastName = updated.LastName;
        existing.DateOfBirth = updated.DateOfBirth;
        existing.Email = updated.Email;
        existing.Biography = updated.Biography;

        await _db.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var author = await _db.Authors.FindAsync(id);
        if (author == null)
            return false;

        _db.Authors.Remove(author);
        await _db.SaveChangesAsync();
        return true;
    }
}
