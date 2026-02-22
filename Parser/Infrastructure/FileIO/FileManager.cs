using Parser.Infrastructure.FileIO.Contracts;

namespace Parser.Infrastructure.FileIO;

public class FileManager : IFileManager
{
    public async Task WriteAsync(Stream stream, string path)
    {
        stream.Position = 0;
        await using var fileStream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 4096, true);
        await stream.CopyToAsync(fileStream);
    }

    public Task<Stream> ReadAsync(string path)
    {
        Stream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true);
        return Task.FromResult(stream);
    }
}