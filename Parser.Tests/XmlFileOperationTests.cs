using System.Text;
using Moq;
using Parser.Application.Store;
using Parser.Enums;
using Parser.Infrastructure.FileIO.Contracts;
using Parser.Infrastructure.FileIO;
using Parser.Infrastructure.Operations;
using Parser.Infrastructure.Serializer;
using Parser.Models;

namespace Parser.Tests;

public class XmlFileOperationTests
{
    private Mock<IFileManager> _fileManagerMock;
    private XmlFileOperation _xmlFileOperation;
    private Books _books;
    private MemoryStream _storedStream;
    private string fileName;
    
    [SetUp]
    public void Setup()
    {
        _fileManagerMock = new Mock<IFileManager>();
        _xmlFileOperation = new XmlFileOperation(_fileManagerMock.Object);
        
        _books = new Books();
        
        _books.BookList.Add(new Book (author: "King", title: "The Ugly Duckling" , pages: 40) );
        _books.BookList.Add(new Book (author: "King", title: "The Lion King" , pages: 48) );
        _books.BookList.Add(new Book (author: "Andersen", title: "The Little Mermaid" , pages: 112) );
        _books.BookList.Add(new Book (author: "Andersen", title: "Snow White and the Seven Dwarfs" , pages: 96));
        
        fileName = "books.xml";
    }


    [Test]
    public async Task ReadAndWriteXmlFileOperation_ShouldReturnSameBooks()
    {
        var serializer = SerializerFactory.Create(SerializerType.Xml);
        
        var memoryStream = await serializer.SerializeAsync(_books);
        
        _fileManagerMock
            .Setup(f => f.WriteAsync(It.IsAny<Stream>(), fileName))
            .Returns(Task.CompletedTask);
        
        _fileManagerMock
            .Setup(f => f.ReadAsync(fileName))
            .ReturnsAsync(memoryStream);
        
        
        await _xmlFileOperation.WriteAsync(_books, fileName);
        
        var readBooks = await _xmlFileOperation.LoadAsync<Books>(fileName);
        
        Assert.That(readBooks, Is.Not.Null);
        
        Assert.That(readBooks.BookList.All(books => _books.BookList.Contains(books)), Is.True);
        
        _fileManagerMock.Verify(
            f => f.WriteAsync(It.IsAny<Stream>(), fileName),
            Times.Once);

        _fileManagerMock.Verify(
            f => f.ReadAsync(fileName),
            Times.Once);
        
    }
    
}