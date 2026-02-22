namespace Parser.Exceptions;

public sealed class DuplicateRecordException(string message) : Exception(message);