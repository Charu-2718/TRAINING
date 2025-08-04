using Assignment2.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Assignment2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Author> Authors => Set<Author>();
        public DbSet<Book> Books => Set<Book>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Author>()
                .Property(a => a.Biography)
                .HasDefaultValue(string.Empty);

            // Seed Authors
            modelBuilder.Entity<Author>().HasData(
                new Author
                {
                    Id = 1,
                    FirstName = "Robert",
                    LastName = "Martin",
                    DateOfBirth = new DateTime(1952, 12, 5),
                    Email = "unclebob@example.com",
                    Biography = "Software engineer and author of Clean Code."
                },
                new Author
                {
                    Id = 2,
                    FirstName = "Andrew",
                    LastName = "Hunt",
                    DateOfBirth = new DateTime(1964, 1, 1),
                    Email = "andrew.hunt@example.com",
                    Biography = "Co-author of The Pragmatic Programmer."
                }
            );

            // Seed Books
            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    Id = 1,
                    Title = "Clean Code",
                    Isbn = "9780132350884",
                    Pages = 464,
                    PublishedDate = new DateTime(2008, 8, 1),
                    Price = 45.99m,
                    IsAvailable = true,
                    AuthorId = 1
                },
                new Book
                {
                    Id = 2,
                    Title = "The Pragmatic Programmer",
                    Isbn = "9780201616224",
                    Pages = 352,
                    PublishedDate = new DateTime(1999, 10, 20),
                    Price = 39.99m,
                    IsAvailable = true,
                    AuthorId = 2
                }
            );
        }
    }
}
