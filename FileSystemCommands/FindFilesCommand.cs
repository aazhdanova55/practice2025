using System.Collections.Generic;
using System.IO;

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