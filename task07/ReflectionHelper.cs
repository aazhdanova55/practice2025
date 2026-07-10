using System;
using System.Reflection;

public static class ReflectionHelper
{
    public static void PrintTypeInfo(Type type)
    {
        var displayName = type.GetCustomAttribute<DisplayNameAttribute>();
        if (displayName != null)
            Console.WriteLine($"  Отображаемое имя класса: {displayName.DisplayName}");

        var version = type.GetCustomAttribute<VersionAttribute>();
        if (version != null)
            Console.WriteLine($"  Версия: {version.Major}.{version.Minor}");

        foreach (var method in type.GetMethods())
        {
            var dispName = method.GetCustomAttribute<DisplayNameAttribute>();
            if (dispName != null)
                Console.WriteLine($"Метод {method.Name} {dispName.DisplayName}");
        }

        foreach (var prop in type.GetProperties())
        {
            var dispName = prop.GetCustomAttribute<DisplayNameAttribute>();
            if (dispName != null)
                Console.WriteLine($"Свойство {prop.Name} {dispName.DisplayName}");
        }
    }
}