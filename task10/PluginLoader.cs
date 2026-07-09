using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

public class PluginLoader
{
    public void LoadPlugins (string x)
    {
        if (!Directory.Exists(x))
        {
            Console.WriteLine($"Папка не найдена: {x}");
            return;
        }
        string[] files = Directory.GetFiles(x, "*.dll");

        if (files.Length == 0)
        {
            Console.WriteLine($"В папке {x} нет DLL-файлов.");
            return;
        }
        Dictionary<string, Type> plugins = new();
        Dictionary<string, List<string>> graph = new();
        foreach (var file in files)
        {
            Console.WriteLine($"{Path.GetFileName(file)}");
            try
            {
                var ddl = Assembly.LoadFrom(file);
                foreach (var type in ddl.GetTypes())
                {
                    var attr = type.GetCustomAttribute<PluginLoadAttribute>();

                    if (attr != null && typeof(ICommand).IsAssignableFrom(type))
                    {
                        plugins[attr.Name] = type;
                        graph[attr.Name] = attr.Dependencies.ToList();
                        
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Ошибка загрузки {Path.GetFileName(file)}: {ex.Message}");
            }
        }
        if (plugins.Count == 0)
        {
            Console.WriteLine("Плагины не найдены");
            return;
        }
        List<string> order = new();
        HashSet<string> visited = new();
        void DFS(string plugin)
        {
            if (visited.Contains(plugin))
                return;

            visited.Add(plugin);

            foreach (var v in graph[plugin])
            {
                if (graph.ContainsKey(v))
                {
                    DFS(v);
                }
            }

            order.Add(plugin);
        }

        foreach (var plugin in graph.Keys)
        {
            DFS(plugin);
        }
        foreach (var name in order)
        {
            try
            {
                Type type = plugins[name];
                var plugin = (ICommand)Activator.CreateInstance(type);

                Console.WriteLine($"Плагин: {name}");
                plugin.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Ошибка выполнения плагина {name}: {ex.Message}");
            }
            
        }

    }
}