using System;
using System.IO;
using Xunit;

public class ProgramTest
{
    [Fact]
    public void Main_ShouldPrintMetadata()
    {
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        string path = Path.Combine(Environment.CurrentDirectory, "FileSystemCommands.dll");
        Program.Main(new string[] { path });

        var output = stringWriter.ToString();

        Assert.Contains("Класс: DirectorySizeCommand", output);
        Assert.Contains("Класс: FindFilesCommand", output);

        Assert.Contains("Атрибут DisplayNameAttribute", output);
        Assert.Contains("Атрибут VersionAttribute", output);

        Assert.Contains("Конструктор .ctor, параметры: String path", output);
        Assert.Contains("Конструктор .ctor, параметры: String path, String mask", output);

        Assert.Contains("Метод Void Execute, параметры:", output);
        Assert.Contains("Метод Int64 get_Size, параметры:", output);
        Assert.Contains("Метод Void set_Size, параметры: Int64 value", output);

        Console.SetOut(new StreamWriter(Console.OpenStandardOutput()));
    }

    [Fact]
    public void Main_FileNotFound()
    {
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        Program.Main(new string[] { "lalala.dll" });

        var output = stringWriter.ToString();
        Assert.Contains("Файл не найден", output);

        Console.SetOut(new StreamWriter(Console.OpenStandardOutput()));
    }
}