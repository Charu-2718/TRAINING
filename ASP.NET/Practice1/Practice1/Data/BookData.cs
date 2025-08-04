using Practice1.Models;
using System.Reflection;

namespace Practice1.Data
{
    public static class BookData
    {
        public static List<Book> Books = new List<Book>()
        {
            new Book{ Id = 1, Title = "Snake" , Author = "Hiss", Description = "This is story about a snake."},
            new Book{ Id = 2, Title = "Cat" , Author = "Meow", Description = "This is story about a cat."},
            new Book{ Id = 3, Title = "Dog" , Author = "Bark", Description = "This is story about a dog."},
            new Book{ Id = 4, Title = "Elephant" , Author = "Trumpet", Description = "This is story about an elephant."},
            new Book{ Id = 5, Title = "Lion" , Author = "Roar", Description = "This is story about a lion."},
            new Book{ Id = 6, Title = "C# Basics",     Author = "John Doe",  Description = "Intro to C# language." },
            new Book{ Id = 7, Title = "ASP.NET Core",   Author = "Jane Smith",Description = "Build web APIs with ASP.NET Core." }
        };

    }
}
