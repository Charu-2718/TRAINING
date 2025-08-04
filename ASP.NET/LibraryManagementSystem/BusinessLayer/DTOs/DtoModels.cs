namespace Assinment2.DTOs
{
    // Book DTOs - used to transfer book data in and out of API

    // Data needed when creating a new book
    public class BookCreateDto
    {
        public string Title { get; set; } = null!; // Book title
        public string Isbn { get; set; } = null!; // ISBN identifier
        public int Pages { get; set; } // Number of pages
        public DateTime PublishedDate { get; set; } // When it was published
        public decimal Price { get; set; } // Price of the book
        public bool IsAvailable { get; set; } // Availability flag
        public int AuthorId { get; set; } // Which author wrote it (by Id)
    }

    // Data for updating an existing book (includes its Id)
    public class BookUpdateDto : BookCreateDto
    {
        public int Id { get; set; } // The book's identifier to update
    }

    // Data returned when reading a book (includes author summary)
    public class BookReadDto
    {
        public int Id { get; set; } // Book Id
        public string Title { get; set; } = null!; // Title
        public string Isbn { get; set; } = null!; // ISBN
        public int Pages { get; set; } // Page count
        public DateTime PublishedDate { get; set; } // Publication date
        public decimal Price { get; set; } // Price
        public bool IsAvailable { get; set; } // Availability
        public AuthorSummaryDto Author { get; set; } = null!; // Basic info about the author
    }

    // Author DTOs - used to transfer author data

    // Data needed when creating a new author
    public class AuthorCreateDto
    {
        public string FirstName { get; set; } = null!; // Author's first name
        public string LastName { get; set; } = null!; // Author's last name
        public DateTime DateOfBirth { get; set; } // Birth date
        public string Email { get; set; } = null!; // Contact email
        public string? Biography { get; set; } // Optional bio
    }

    // Data for updating an author (includes Id)
    public class AuthorUpdateDto : AuthorCreateDto
    {
        public int Id { get; set; } // The author's identifier to update
    }

    // Data returned when reading an author (includes list of their books)
    public class AuthorReadDto
    {
        public int Id { get; set; } // Author Id
        public string FirstName { get; set; } = null!; // First name
        public string LastName { get; set; } = null!; // Last name
        public DateTime DateOfBirth { get; set; } // Birth date
        public string Email { get; set; } = null!; // Email
        public string? Biography { get; set; } // Bio if any
        public IEnumerable<BookSummaryDto> Books { get; set; } = Array.Empty<BookSummaryDto>(); // Their books (summary)
    }

    // Small summary of author used inside other DTOs (to avoid full nesting)
    public class AuthorSummaryDto
    {
        public int Id { get; set; } // Author Id
        public string FirstName { get; set; } = null!; // First name
        public string LastName { get; set; } = null!; // Last name
    }

    // Small summary of book used in author responses
    public class BookSummaryDto
    {
        public int Id { get; set; } // Book Id
        public string Title { get; set; } = null!; // Title
    }
}
