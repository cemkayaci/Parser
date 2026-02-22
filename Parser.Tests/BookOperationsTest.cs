using Moq;
using Parser.Application.Operations;
using Parser.Application.Operations.Contracts;
using Parser.Infrastructure.Operations.Contracts;
using Parser.Models;

namespace Parser.Tests;

public class BookOperationsTest
{
    private Mock<IFileOperations> _fileOperationsMock;
    private IBookOperations _bookOperations;
    private List<Book> _booksList = null;
    private Books books = null;
    private string _fileName = null!;
    
    [SetUp]
    public void Setup()
    {
        _fileOperationsMock = new Mock<IFileOperations>();
        _bookOperations = new BookOperations(_fileOperationsMock.Object);
        
        _booksList =
        [
            new Book(author: "King", title:  "The Ugly Duckling", pages: 40),
            new Book (author: "King", title: "The Lion King" , pages: 48),
            new Book (author: "Andersen", title: "The Little Mermaid" , pages: 112),
            new Book (author: "Andersen", title: "Snow White and the Seven Dwarfs" , pages:96),
            new Book (author : "James", title: "The Lion King", pages: 77),
            new Book (author: "James", title: "Sleeping Beauty", pages: 66)
        ];

        books = new();
        books.BookList = _booksList;
        
        _fileName = "books.xml";

    }

    [Test]
    public async Task CreateAndViewBooks_ShouldReturnCreatedBooks()
    {
        _fileOperationsMock
            .Setup(x => x.WriteAsync(books, _fileName))
            .Returns(Task.CompletedTask);

        _fileOperationsMock
            .Setup(x => x.LoadAsync<Books>(_fileName))
            .ReturnsAsync(books);
        
        await _bookOperations.CreateAsync(_fileName, _booksList);
        
        var returnedBooks = await _bookOperations.ViewAsync(_fileName);
        
        Assert.That(_booksList.All(allBooks => returnedBooks.Contains(allBooks) ), Is.True);
        
        _fileOperationsMock.Verify(
            x => x.WriteAsync(It.IsAny<Books>(), _fileName),
            Times.Once);
        
        _fileOperationsMock.Verify(
            x => x.LoadAsync<Books>(_fileName),
            Times.Once);
        
    }

    [Test]
    public async Task CreateAndSortBooks_ShouldReturnSortedBooks()
    {
        _fileOperationsMock
            .Setup(x => x.WriteAsync(books, _fileName))
            .Returns(Task.CompletedTask);

        _fileOperationsMock
            .Setup(x => x.LoadAsync<Books>(_fileName))
            .ReturnsAsync(books);
        
        await _bookOperations.CreateAsync(_fileName, _booksList);
        
        var sortedBooks = await _bookOperations.SortByAuthorAndTitle(_fileName);
        
        Assert.That(sortedBooks.First(), Is.EqualTo(new Book  (author: "Andersen", title: "Snow White and the Seven Dwarfs", pages: 96)));
        Assert.That(sortedBooks.Last(), Is.EqualTo(new Book (author: "King", title : "The Ugly Duckling", pages: 40 )));
        
        _fileOperationsMock.Verify(
            x => x.WriteAsync(It.IsAny<Books>(), _fileName),
            Times.Once);
        
        _fileOperationsMock.Verify(
            x => x.LoadAsync<Books>(_fileName),
            Times.Once);
    }
    
    [Test]
    public async Task CreateAndSearchByTitleBooks_ShouldReturnSearchedBooks()
    {
          _fileOperationsMock
            .Setup(x => x.WriteAsync(books, _fileName))
            .Returns(Task.CompletedTask);

        _fileOperationsMock
            .Setup(x => x.LoadAsync<Books>(_fileName))
            .ReturnsAsync(books);
        
        await _bookOperations.CreateAsync(_fileName, _booksList);
        
        var searchedBooks = await _bookOperations.SearchByTitleAsync(_fileName, "lion");
        
        Assert.That(searchedBooks.Contains(new Book (author : "James", title: "The Lion King", pages: 77)), Is.True);
        
        Assert.That(searchedBooks.Contains(new Book (author: "King", title: "The Lion King" , pages: 48)), Is.True);
        
        _fileOperationsMock.Verify(
            x => x.WriteAsync(It.IsAny<Books>(), _fileName),
            Times.Once);
        
        _fileOperationsMock.Verify(
            x => x.LoadAsync<Books>(_fileName),
            Times.Once);
    }

    [Test]
    public async Task CreateEditAndView_ShouldReturnAddedBooksAsEdit()
    {
        _fileOperationsMock
            .Setup(x => x.WriteAsync(books, _fileName))
            .Returns(Task.CompletedTask);

        _fileOperationsMock
            .Setup(x => x.LoadAsync<Books>(_fileName))
            .ReturnsAsync(books);
        
        await _bookOperations.CreateAsync(_fileName, _booksList);

        List<Book> booksToAdded =
        [
            new Book (author: "Author1", title: "Book1" , pages:33),
            new Book (author : "Author2", title: "Book2", pages: 44),
        ];
        
        await _bookOperations.EditAsync(_fileName, booksToAdded);
        
        var editedBooks = await _bookOperations.ViewAsync(_fileName);
        
        Assert.That(booksToAdded.All(modifiedRecords => editedBooks.Contains(modifiedRecords) ), Is.True);
        
        _fileOperationsMock.Verify(
            x => x.WriteAsync(It.IsAny<Books>(), _fileName),
            Times.AtLeastOnce);
        
        _fileOperationsMock.Verify(
            x => x.LoadAsync<Books>(_fileName),
            Times.AtLeastOnce);
        
    }
    
}