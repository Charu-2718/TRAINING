using Practice1.Models;
using System;
namespace Practice1.Services
{
    //An interface is a contract that lists methods a “book service”
    //must provide. There is no implementation here—only method signatures.

    public interface IBookService
    {
        List<Book> GetAllBooks();//read all books
        Book GetBookById(int id);//read a single book by id

        Book CreateBook(Book newBook, out string errorMessage);//create a new book
        Book UpdateBook(int id, Book update); //update the book name
        bool DeleteById(int Id);//delete the book by using id

        //Search with optional filters. Any null/empty filter is ignored.
        List<Book> Search(string author = null);

    }
}
