using Parser.Models;

namespace Parser.Application.Operations.Contracts;

public interface IBookOperations
{
     Task<List<Book>> ViewAsync(string fileName);
     
     Task CreateAsync(string fileName, List<Book> booksCreated);
     
     Task EditAsync(string fileName, List<Book> booksAdded);

     Task<List<Book>> SortByAuthorAndTitle(string fileName);
     
     Task<List<Book>> SearchByTitleAsync(string fileName, string title);
}