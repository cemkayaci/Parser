using Parser.Application.Operations.Contracts;
using Parser.Application.Store;
using Parser.Exceptions;
using Parser.Infrastructure.Operations;
using Parser.Infrastructure.Operations.Contracts;
using Parser.Models;

namespace Parser.Application.Operations;

public class BookOperations(IFileOperations xmlFileOperation) : IBookOperations
{
    public async Task<List<Book>> ViewAsync(string fileName)
    {
       var books = await xmlFileOperation.LoadAsync<Books>(fileName);

       return books.BookList;
    }

    public async Task CreateAsync(string fileName, List<Book> booksCreated)
    {
        var books = new Books();
        
        var bookStore = new BookStore(books);
        
        bookStore.AddBooks(booksCreated);
        
        var finalBooks = bookStore.GetBooks();
        
        await xmlFileOperation.WriteAsync(finalBooks, fileName);
    }

    public async Task EditAsync(string fileName, List<Book> booksAdded)
    {
        var books = await xmlFileOperation.LoadAsync<Books>(fileName);
        
        var bookStore = new BookStore(books);
        
        bookStore.AddBooks(booksAdded);

        var finalBooks = bookStore.GetBooks();
        
        await xmlFileOperation.WriteAsync(finalBooks, fileName);
        
    }

    public async Task<List<Book>> SortByAuthorAndTitle(string fileName)
    {
        var books = await xmlFileOperation.LoadAsync<Books>(fileName);
        
        var bookStore = new BookStore(books);
        
        return bookStore.SortByAuthorAndTitle();
    }

    public async Task<List<Book>> SearchByTitleAsync(string fileName, string title)
    {
        var books = await xmlFileOperation.LoadAsync<Books>(fileName);
        
        var bookStore = new BookStore(books);
        
        return bookStore.SearchByTitle(title);
    }
}