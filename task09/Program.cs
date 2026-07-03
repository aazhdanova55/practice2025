using System;
using System.IO;
using System.Reflection;
using System.Linq;

public class Program
{
    public static void Main(string[] args)
    {
        string path = args[0];

        if (!File.Exists(path))
        {
            Console.WriteLine($"Файл не найден: {path}");
            return;
        }

        var ddl = Assembly.LoadFrom(path);

        Console.WriteLine($"МЕТАДАННЫЕ БИБЛИОТЕКИ");

        foreach (var type in ddl.GetTypes())
        {
            if (type.IsClass)
            {
                Console.WriteLine($"Класс: {type.Name}");

                var attributes = type.GetCustomAttributes();
                if (attributes.Count() > 0)
                {
                    foreach (var a in attributes)
                    {
                        Console.WriteLine($" Атрибут {a.GetType().Name}");
                    }
                }

                var constructors = type.GetConstructors();
                if (constructors.Count() > 0)
                {
                    foreach (var c in constructors)
                    {
                        string param = string.Join(", ", c.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));
                        Console.WriteLine($" Конструктор {c.Name}, параметры: {param}");
                    }
                }

                var methods = type.GetMethods();
                if (methods.Count() > 0)
                {
                    foreach (var m in methods)
                    {
                        string param = string.Join(", ", m.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));
                        Console.WriteLine($" Метод {m.ReturnType.Name} {m.Name}, параметры: {param}");
                    }
                }
            }
        }
    }
}