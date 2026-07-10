using System;
using System.IO;
using Xunit;
public class FileSystemCommandsTests
{
    [Fact]
    public void DirectorySizeCommand_ShouldCalculateSize()
    {
        var testDir = Path.Combine(Path.GetTempPath(), "TestDir");
        Directory.CreateDirectory(testDir);
        File.WriteAllText(Path.Combine(testDir, "test1.txt"), "Hello");
        File.WriteAllText(Path.Combine(testDir, "test2.txt"), "World");

        var command = new DirectorySizeCommand(testDir);
        command.Execute();
        Assert.Equal(10, command.Size);

        Directory.Delete(testDir, true);
    }
    [Fact]
    public void FindFilesCommand_ShouldFindMatchingFiles()
    {
        var testDir = Path.Combine(Path.GetTempPath(), "TestDir");
        Directory.CreateDirectory(testDir);
        File.WriteAllText(Path.Combine(testDir, "file1.txt"), "Text");
        File.WriteAllText(Path.Combine(testDir, "file2.log"), "Log");

        var command = new FindFilesCommand(testDir, "*.txt");
        command.Execute(); 
        Assert.Single(command.Files); 
        Assert.Contains("file1.txt", command.Files[0]); 
        Assert.DoesNotContain("file2.log", command.Files[0]);

        Directory.Delete(testDir, true);
    }
    [Fact]
    public void Main_ShouldPrintCommandNames()
    {
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);
        Program.Main(new string[] { });
        var output = stringWriter.ToString();

        Assert.Contains("DirectorySizeCommand", output);
        Assert.Contains("FindFilesCommand", output);

        Console.SetOut(new StreamWriter(Console.OpenStandardOutput()));
    }
}