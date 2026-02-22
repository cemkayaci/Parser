using System.Text;
using Parser.Infrastructure.FileIO;

namespace Parser.Tests;

public class FileIoTests
{
    private string _fileName;
    private FileManager _fileManager;
  
    [SetUp]
    public void Setup()
    {
        _fileManager = new FileManager();
        _fileName =  "FileWriteReadTest.txt";
    }

    [Test]
    public async Task WriteAndReadFile_ShouldReturnSameString()
    {
        string inputString = "1122334455";
        
        byte[] byteArray = Encoding.UTF8.GetBytes(inputString);
       
        MemoryStream stream = new MemoryStream(byteArray);

        await _fileManager.WriteAsync(stream, _fileName);

        var readStream= await _fileManager.ReadAsync(_fileName);
        
        readStream.Position = 0;

        Assert.That(readStream.CanRead, Is.True);

        using var reader = new StreamReader(readStream, Encoding.UTF8);
        
        var readString = await reader.ReadToEndAsync();
        
        Assert.That(inputString.Equals(readString, StringComparison.OrdinalIgnoreCase), Is.True);
    }

    [TearDown]
    public void Cleanup()
    {
        File.Delete(_fileName);
    }
}