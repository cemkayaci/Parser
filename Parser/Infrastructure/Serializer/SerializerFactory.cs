using Parser.Enums;
using Parser.Exceptions;
using Parser.Infrastructure.Serializer.Contracts;

namespace Parser.Infrastructure.Serializer;

public static class SerializerFactory
{
    public static ISerializer Create(SerializerType type)
    {
        return type switch
        {
            SerializerType.Xml => new XmlSerializerStrategy(),
            _ => throw new NotSupportedSerializerException("Not supported serializer initialized.")
        };
    }
}