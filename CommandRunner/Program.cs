using System;
using System.IO;
using System.Reflection;

public class Program
{
    public static void Main(string[] args)
    {
        string ddlpath = Path.Combine(Environment.CurrentDirectory, "FileSystemCommands.dll");
        var ddl = Assembly.LoadFrom(ddlpath);
        foreach (var type in ddl.GetTypes())
        {
            if (typeof(ICommand).IsAssignableFrom(type) && !type.IsInterface)
            {
                if (type == typeof(DirectorySizeCommand))
                {
                    string path = ".";
                    if (args.Length > 0) path = args[0];
                    var command = new DirectorySizeCommand(path);
                    command.Execute();
                    Console.WriteLine($"Команда {type.Name} выполнена\n");
                    Console.WriteLine($"Размер папки: {command.Size}");
                }
                else if (type == typeof(FindFilesCommand))
                {
                    string path = ".";
                    if (args.Length > 0) path = args[0];
                    string mask = "*.*";
                    if (args.Length > 1) mask = args[1];
                    var command = new FindFilesCommand(path, mask);
                    command.Execute();
                    Console.WriteLine($"Команда {type.Name} выполнена\n");
                    Console.WriteLine($"Найдено файлов: {command.Files.Count}");
                }

            }
        }

    }
}