using Parser.Application.Store;
using Parser.Models;

namespace Parser.Tests;

public class BookStoreTests
{
    private BookStore _bookStore = null!;
    private Books _books = null!;
    
    [SetUp]
    public void Setup()
    {
        _books = new Books();

         _books.BookList.Add(new Book(author: "King", title:  "The Ugly Duckling", pages: 40));
         _books.BookList.Add(new Book (author: "King", title: "The Lion King" , pages: 48));
         _books.BookList.Add(new Book (author: "Andersen", title: "The Little Mermaid" , pages: 112));
         _books.BookList.Add(new Book (author: "Andersen", title: "Snow White and the Seven Dwarfs" , pages:96));
        
        _bookStore = new(_books);
    }

    [Test]
    public void AddedNewBooks_ShouldBeReturnedInEntireList()
    {
        List<Book> bookList =
        [
            new Book (author : "James", title: "The Lion King", pages: 77),
            new Book (author: "James", title: "Sleeping Beauty", pages: 66)
        ];
        
        Assert.That(_books.BookList.Count, Is.EqualTo(4));
        
        _bookStore.AddBooks(bookList);
        
        var finalList = _bookStore.GetBooks();
        
        Assert.That(bookList.All(books => finalList.BookList.Contains(books)), Is.True);
    }

    [Test]
    public void Sorting_ShouldReturnSortedBooksByAuthorAndTitle()
    {
        List<Book> bookList =
        [
            new Book (author : "James", title: "The Lion King", pages: 77),
            new Book (author: "James", title: "Sleeping Beauty", pages: 66)
        ];
        
        _bookStore.AddBooks(bookList);
        
        var sortedBooks = _bookStore.SortByAuthorAndTitle();
        
        Assert.That(sortedBooks.First(), Is.EqualTo(new Book  (author: "Andersen", title: "Snow White and the Seven Dwarfs", pages: 96)));
        Assert.That(sortedBooks.Last(), Is.EqualTo(new Book (author: "King", title : "The Ugly Duckling", pages: 40 )));
    }

    [Test]
    public void Searching_ShouldReturnExpectedBooks()
    {
        List<Book> bookList =
        [
            new Book (author : "James", title: "The Lion King", pages: 77),
            new Book (author: "James", title: "Sleeping Beauty", pages: 66)
        ];
        
        _bookStore.AddBooks(bookList);
        
        var foundBooks = _bookStore.SearchByTitle("the lion");
        
        Assert.That(foundBooks.Contains(new Book (author : "James", title: "The Lion King", pages: 77)), Is.True);
        
        Assert.That(foundBooks.Contains(new Book (author: "King", title: "The Lion King" , pages: 48)), Is.True);
    }
}
