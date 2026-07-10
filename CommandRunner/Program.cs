using System;
using System.IO;
using System.Reflection;

public class Program
{
    public static void Main(string[] args)
    {
        string ddlpath = Path.Combine(Environment.CurrentDirectory, "FileSystemCommands.dll");
        Assembly ddl = null;
        try
        {
            ddl = Assembly.LoadFrom(ddlpath);
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"Библиотека не найдена: {dllpath}");
            return;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки DLL: {ex.Message}");
            return;
        }
        if (ddl == null)
        {
            Console.WriteLine("Не удалось загрузить библиотеку.");
            return;
        }
        foreach (var type in ddl.GetTypes())
        {
            if (typeof(ICommand).IsAssignableFrom(type) && !type.IsInterface)
            {
                if (type == typeof(DirectorySizeCommand))
                {
                    string path = ".";
                    if (args.Length > 0) path = args[0];
                    var command = (ICommand)Activator.CreateInstance(type, path);
                    command.Execute();

                    Console.WriteLine($"Команда {type.Name} выполнена");
                    Console.WriteLine($"Размер папки: {((DirectorySizeCommand)command).Size}\n");
                }
                else if (type == typeof(FindFilesCommand))
                {
                    string path = ".";
                    if (args.Length > 0) path = args[0];
                    string mask = "*.*";
                    if (args.Length > 1) mask = args[1];
                    var command = (ICommand)Activator.CreateInstance(type, path, mask);
                    command.Execute();

                    Console.WriteLine($"Команда {type.Name} выполнена");
                    Console.WriteLine($"Найдено файлов: {((FindFilesCommand)command).Files.Count}\n");
                }

            }
        }

    }
}