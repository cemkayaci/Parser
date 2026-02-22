namespace Parser.Infrastructure.Serializer.Contracts;

public interface ISerializer
{
    Task<Stream> SerializeAsync<T>(T data, CancellationToken cancellationToken = default);
    Task<T> DeserializeAsync<T>(Stream stream, CancellationToken cancellationToken = default);

}