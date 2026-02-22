namespace Parser.Infrastructure.Operations.Contracts;

public interface IFileOperations
{
    Task WriteAsync<T>(T data, string fileName);
    Task<T> LoadAsync<T>(string fileName);
}