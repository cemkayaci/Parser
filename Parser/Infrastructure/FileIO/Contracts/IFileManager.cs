namespace Parser.Infrastructure.FileIO.Contracts;

public interface IFileManager
{
    Task WriteAsync(Stream stream, string path);
    Task<Stream> ReadAsync(string path);
}