// File: Services/BookService.cs
// Purpose: Implements business logic and enforces your rules.

using Practice1.Data;             // Access the in-memory list
using Practice1.Models;           // Use Book model

namespace Practice1.Services // Services namespace
{
    public class BookService : IBookService // Concrete implementation
    {
        public List<Book> GetAllBooks() // Return all books as-is
        {
            return BookData.Books; // From the fake DB
        }

        public Book GetBookById(int id) // Try to find a book by id
        {
            return BookData.Books.FirstOrDefault(b => b.Id == id); // Returns null if not found
        }

        public Book CreateBook(Book newBook, out string errorMessage) // Create logic with validation
        {
            // Initialize error message as empty
            errorMessage = string.Empty;

            // Validate required fields: Id, Title, Description must be provided
            if (newBook == null) { errorMessage = "Body is required."; return null; } // Body missing
            if (newBook.Id <= 0) { errorMessage = "A positive Id is required."; return null; } // Id required
            if (string.IsNullOrWhiteSpace(newBook.Title)) { errorMessage = "Title is required."; return null; } // Title required
            if (string.IsNullOrWhiteSpace(newBook.Description)) { errorMessage = "Description is required."; return null; } // Description required

            // Enforce: Id must be unique
            bool idExists = BookData.Books.Any(b => b.Id == newBook.Id); // Check duplicate
            if (idExists) { errorMessage = "A book with this Id already exists."; return null; } // Reject duplicate ids

            // If validation passes, add to the list
            BookData.Books.Add(newBook); // Persist in-memory
            return newBook; // Return created book
        }

        public Book UpdateBook(int id, Book update) // Update logic with rules
        {
            // Initialize error message
            //errorMessage = string.Empty;

            // Find the existing book
            var existing = BookData.Books.FirstOrDefault(b => b.Id == id); // Lookup by route id
            //if (existing == null) { errorMessage = "Book not found."; return null; } // Not found

            // If the client sent an Id in the body and it differs, reject (Id cannot change)
            if (update != null && update.Id != 0 && update.Id != id) // Body id present and different
            {
                //errorMessage = "Id cannot be changed."; // Rule violation
                return null; // Fail
            }

            // Optionally validate fields (allow partials or require both? We'll allow empty to mean 'no change')
            // If you want to require Title/Description always provided in update, uncomment checks below:
            // if (string.IsNullOrWhiteSpace(update.Title)) { errorMessage = "Title is required."; return null; }
            // if (string.IsNullOrWhiteSpace(update.Description)) { errorMessage = "Description is required."; return null; }

            // Apply updates only when values are provided (null/empty means keep old value)
            if (update != null) // Ensure body exists
            {
                // If a non-empty Title is provided, update it
                if (!string.IsNullOrWhiteSpace(update.Title))
                    existing.Title = update.Title;

                // If a non-empty Author is provided, update it (Author can be blank to clear if you want)
                if (update.Author != null)
                    existing.Author = update.Author;

                // If a non-empty Description is provided, update it
                if (!string.IsNullOrWhiteSpace(update.Description))
                    existing.Description = update.Description;
            }

            return existing; // Return the updated entity
        }

        public bool DeleteById(int id) // Remove a book by id
        {

            var book = BookData.Books.FirstOrDefault(b => b.Id == id); // Find book
            if (book == null) return false; // Not found
            BookData.Books.Remove(book); // Remove from list
            return true; // Deleted
        }

        public List<Book> Search(string author = null)
        {
            // Start with the full set as a queryable sequence so we can chain Where calls.
            var query = BookData.Books.AsQueryable();

            // Filter by author (contains, case-insensitive). Also guard against null Author.
            if (!string.IsNullOrWhiteSpace(author))
            {
                query = query.Where(b => b.Author != null &&
                                         b.Author.Contains(author, StringComparison.OrdinalIgnoreCase));
            }

            // Materialize the query to a List. (Execution happens here.)
            return query.ToList();
        }
    }
}
