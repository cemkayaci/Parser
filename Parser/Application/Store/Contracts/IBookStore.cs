using Parser.Models;

namespace Parser.Application.Store.Contracts;

public interface IBookStore
{
    void AddBooks(List<Book> books);

    Books GetBooks();
    
    List<Book>  SortByAuthorAndTitle();

    List<Book> SearchByTitle(string titlePart);
}