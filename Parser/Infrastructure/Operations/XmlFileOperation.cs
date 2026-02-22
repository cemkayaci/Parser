using Parser.Enums;
using Parser.Infrastructure.FileIO.Contracts;
using Parser.Infrastructure.Operations.Contracts;
using Parser.Infrastructure.Serializer;

namespace Parser.Infrastructure.Operations;

public class XmlFileOperation(IFileManager fileManager) : IFileOperations
{
    public async Task WriteAsync<T>(T data, string fileName)
    {
        var serializer = SerializerFactory.Create(SerializerType.Xml);

        var stream = await serializer.SerializeAsync(data);

        await fileManager.WriteAsync(stream, fileName);
    }

    public async Task<T> LoadAsync<T>(string fileName)
    {
        var serializer = SerializerFactory.Create(SerializerType.Xml);
        
        var stream =  await fileManager.ReadAsync(fileName);

        return await serializer.DeserializeAsync<T>(stream);
    }
}