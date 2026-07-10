using System.IO;

[DisplayName("Команда для вычисления размера каталога")]
[Version(1, 0)]
public class DirectorySizeCommand : ICommand
{
    private string _path;
    public long Size { get; set; }
    public DirectorySizeCommand(string path)
    {
        _path = path;
    }
    public void Execute()
    {
        long size = 0;
        var info = new DirectoryInfo(_path);
        foreach (var f in info.GetFiles("*", SearchOption.AllDirectories))
        {
            size += f.Length;
        }
        Size = size;
    }
}