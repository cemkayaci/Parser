using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Parser.Infrastructure.Serializer.Contracts;

namespace Parser.Infrastructure.Serializer;

public class XmlSerializerStrategy : ISerializer
{
    public async Task<Stream> SerializeAsync<T>(T data,  CancellationToken cancellationToken = default)
    {
        if (data == null)
            throw new ArgumentNullException("Serializer Data mus not be null.", nameof(data));
        
        var memoryStream = new MemoryStream();

        var serializer = new XmlSerializer(typeof(T));

        var settings = new XmlWriterSettings
        {
            Encoding =  Encoding.UTF8,
            Indent = true,
            Async = true
        };

        await using (var writer = XmlWriter.Create(memoryStream, settings))
        {
            serializer.Serialize(writer, data);
            await writer.FlushAsync();
        }
        
        memoryStream.Position = 0;
        
        return memoryStream;
    }
    
    public async Task<T> DeserializeAsync<T>(Stream stream, CancellationToken cancellationToken = default)
    {
        if (stream == null)
            throw new ArgumentNullException("Deserializer Stream must not be null.", nameof(stream));

        if (!stream.CanRead)
            throw new ArgumentException("Deserializer Stream must be readable.", nameof(stream));
        
        var serializer = new XmlSerializer(typeof(T));
            
        using var reader = XmlReader.Create(stream);
            
        return await Task.Run(() => (T)serializer.Deserialize(reader)!, cancellationToken);
            
    }
}