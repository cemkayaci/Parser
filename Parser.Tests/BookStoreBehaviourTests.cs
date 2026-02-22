using Parser.Application.Store;
using Parser.Exceptions;
using Parser.Models;

namespace Parser.Tests;

public class BookStoreBehaviourTests
{
    private BookStore _bookStore = null!;
    private Books _books = null!;
    
    [SetUp]
    public void Setup()
    {
        _books = new Books();
        _bookStore = new(_books);
    }

    [Test]
    public void AddingDuplicate_ShouldThrowDuplicateRecordException()
    {
        List<Book> bookList =
        [
            new Book (author: "King", title: "The Ugly Duckling" , pages: 40),
            new Book (author: "Andersen", title: "The Little Mermaid", pages: 130),
            new Book (author: "Andersen", title: "The Little Mermaid" , pages: 112)
        ];
        
        Assert.Throws<DuplicateRecordException>(() => _bookStore.AddBooks(bookList));
               
    }

    [Test]
    public void SortingEmptyBookList_ShouldReturnEmptyList()
    {
        var sortedList = _bookStore.SortByAuthorAndTitle();
        
        Assert.That(sortedList.Count, Is.EqualTo(0));
    }
    
    [Test]
    public void SearchingTitleOnEmptyBookList_ShouldReturnEmptyList()
    {
        var bookSearchList = _bookStore.SearchByTitle("Test");
        
        Assert.That(bookSearchList.Count, Is.EqualTo(0));
    }
    
    [Test]
    public void SearchingEmptyOrNullTitleOnEmptyBookList_ShouldReturnEmptyList()
    {
        var searchByEmptyResults = _bookStore.SearchByTitle("");
        
        Assert.That(searchByEmptyResults.Count, Is.EqualTo(0));
        
        var searchByNullResults = _bookStore.SearchByTitle(null!);
        
        Assert.That(searchByEmptyResults.Count, Is.EqualTo(0));
    }
}