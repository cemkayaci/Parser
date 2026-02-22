using System.Xml.Serialization;
using Parser.Exceptions;

namespace Parser.Models;

[XmlRoot("Books")]
public class Books
{
    public Books(){}
    [XmlElement("Book")] public List<Book> BookList { get; set; } = new();
}

public class Book : IEquatable<Book>
{
    [XmlElement("Title")]
    public string Title { get; set; }

    [XmlElement("Author")]
    public string Author { get; set; }  

    [XmlElement("Pages")]
    public int Pages { get; set; }
    
    private Book() { }

    public Book(string author, string title, int pages)
    {
        Author = author;
        Pages = pages;
        Title = title;
        Validate(author, title, pages);
    }
    
    public bool Equals(Book? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Title == other.Title && Author == other.Author;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Book)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Title, Author);
    }

    private void Validate(string author, string title, int pages)
    {
        if (string.IsNullOrWhiteSpace(Author))
            throw new InvalidAuthorException("Author cannot be empty.");
      
        if (string.IsNullOrWhiteSpace(Title))
            throw new InvalidTitleException("Title cannot be empty.");
       
        if (Pages <= 0 )
            throw new InvalidPagesException("Pages numbers must be greater-than 0.");

    }
}