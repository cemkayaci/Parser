using Parser.Application.Store.Contracts;
using Parser.Exceptions;
using Parser.Extensions;
using Parser.Models;

namespace Parser.Application.Store;

public class BookStore: IBookStore
{
    private Books _books; 
    public BookStore(Books books) 
    {
        _books = books;
        
        if (_books == null)
        {
            throw new ArgumentNullException("Books cannot be initialized as null");
        }
    }
    
    public Books GetBooks() => _books;
    
    public void AddBooks(List<Book> booksAdded)
    {
        _books.BookList.AddRange(booksAdded);

        if (_books.BookList.ContainsDuplicates())
        {
            throw new DuplicateRecordException("Duplicate books found while adding books.");
        }
    }
    
    public List<Book> SortByAuthorAndTitle()
    {
        return _books.BookList
            .OrderBy(b => b.Author)
            .ThenBy(b => b.Title)
            .ToList();
    }

    public List<Book> SearchByTitle(string titlePart)
    {
        if (string.IsNullOrWhiteSpace(titlePart))
            return new();

        return _books.BookList
            .Where(b => b.Title.Contains(titlePart, StringComparison.OrdinalIgnoreCase))
            .ToList();

    }
}