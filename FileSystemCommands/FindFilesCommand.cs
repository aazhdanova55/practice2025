using System.Collections.Generic;
using System.IO;
[DisplayName("Команда для поиска файлов по маске")]
[Version(1, 0)]
public class FindFilesCommand : ICommand
{
    private string _path;
    private string _mask;
    public List<string> Files { get; set; }

    public FindFilesCommand(string path, string mask)
    {
        _path = path;
        _mask = mask;
    }
    public void Execute()
    {
        Files = new List<string>();
        var info = new DirectoryInfo(_path);
        foreach (var f in info.GetFiles(_mask, SearchOption.AllDirectories))
        {
            Files.Add(f.FullName);
        }
    }
}