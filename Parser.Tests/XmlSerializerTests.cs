using System.Xml.Serialization;
using Parser.Enums;
using Parser.Exceptions;
using Parser.Infrastructure.Serializer;
using Parser.Models;

namespace Parser.Tests;

public class XmlSerializerTests
{
    private  XmlSerializerStrategy _xmlSerializer = null!;
    private Books _books = null!;
    [SetUp]
    public void Setup()
    {
        _xmlSerializer = new XmlSerializerStrategy();
        _books = new Books();
        
        _books.BookList.Add(new Book (author: "King", title: "The Ugly Duckling" , pages: 40) );
        _books.BookList.Add(new Book (author: "King", title: "The Lion King" , pages: 48) );
    }

    [Test]
    public void SerializeAsyncWithNull_ShouldThrowArgumentNullException()
    {
        Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await _xmlSerializer.SerializeAsync<Books>(null!));
    }
    
    [Test]
    public void SerializeFactory_ShouldThrowANotSupportedSerializerExceptionWithUndevelopedType()
    {
        Assert.Throws<NotSupportedSerializerException>(() => SerializerFactory.Create(SerializerType.Json));
    }
    
    [Test]
    public void DeserializeAsyncWithNullStream_ShouldThrowArgumentNullException()
    {
        var xmlSerializer = SerializerFactory.Create(SerializerType.Xml);
        
        Assert.ThrowsAsync<ArgumentNullException>( async()=> await xmlSerializer.DeserializeAsync<Books>(null!) );
    }
    
    [Test]
    public void SerializeFactory_ShouldReturnExpectedSerializer()
    {
        var xmlSerializer = SerializerFactory.Create(SerializerType.Xml);
        
        Assert.That(xmlSerializer, Is.TypeOf<XmlSerializerStrategy>());
    }

    [Test]
    public async Task SerializeAndDeserialiaze_ShouldReturnSameBooks()
    {
        var serializer = SerializerFactory.Create(SerializerType.Xml);
        
        var serializedStream = await serializer.SerializeAsync(_books);
         
        Assert.That(serializedStream.CanRead, Is.True);
        
        var deserializedBooks = await serializer.DeserializeAsync<Books>(serializedStream);
        
        Assert.That(deserializedBooks, Is.Not.Null);
        
        Assert.That(deserializedBooks.BookList.SequenceEqual(_books.BookList), Is.True);
        
    }
    
}