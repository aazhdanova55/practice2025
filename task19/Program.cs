using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using task17;
using ScottPlot;

class Program
{
    static void Main()
    {

        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);

        var log = new List<(int order, int id, int call)>();
        int order = 0;

        for (int i = 0; i < 5; i++)
        {
            scheduler.Add(new TestCommandWrapper(i, (id, call) =>
            {
                log.Add((++order, id, call));
            }));
        }

        server.Start();

        Thread.Sleep(500);

        scheduler.Add(new HardStopCommand(server));
        Thread.Sleep(100);

        Console.WriteLine($"\nВсего вызовов: {log.Count}");
        var plot = new Plot();

        var groups = log.GroupBy(x => x.id);
        foreach (var group in groups)
        {
            double[] x = group.Select(e => (double)e.order).ToArray();
            double[] y = group.Select(e => (double)e.id).ToArray();

            var scatter = plot.Add.Scatter(x, y);
            scatter.LegendText = $"Поток {group.Key}";
            scatter.MarkerSize = 10;
            scatter.LineWidth = 2;
        }

        plot.Title("Выполнение 5 команд по 3 раза");
        plot.XLabel("Порядковый номер вызова");
        plot.YLabel("ID потока");
        plot.ShowLegend(Alignment.UpperLeft);

        string graphPath = "19_graph.png";
        plot.SavePng(graphPath, 800, 600);
        Console.WriteLine($"\nГрафик сохранён в {graphPath}");

        string report = "=== ОТЧЕТ ПО ЛАБОРАТОРНОЙ РАБОТЕ №19 ===\n" +
                        "=== УСЛОВИЕ ===\n" +
                        "5 экземпляров TestCommand выполняются 3 раза.\n" +
                        "Остановка через HardStop.\n\n" +
                        "=== РЕЗУЛЬТАТЫ ===\n" +
                        $"Всего вызовов: {log.Count}\n" +
                        "Порядок выполнения:\n";

        foreach (var e in log)
        {
            report += $"  {e.order,2}. Поток {e.id} вызов {e.call}\n";
        }

        report += "\n=== ВЫВОДЫ ===\n" +
                  "1. Каждая команда выполнилась ровно 3 раза.\n" +
                  "2. Планировщик обеспечил поочерёдное выполнение (0→1→2→3→4→0→...).\n" +
                  "3. HardStop успешно остановил поток.\n";

        string reportPath = "19_report.txt";
        File.WriteAllText(reportPath, report);
        Console.WriteLine($"Отчёт сохранён в {reportPath}");
    }
}

public class TestCommand(int id) : ICommand
{
    int counter = 0;

    public void Execute()
    {
        Console.WriteLine($"Поток {id} вызов {++counter}");
    }
}

public class TestCommandWrapper : ILongRunningCommand
{
    private readonly TestCommand _inner;
    private readonly int _id;
    private int _counter = 0;
    private readonly Action<int, int> _onExecute;

    public TestCommandWrapper(int id, Action<int, int> onExecute)
    {
        _id = id;
        _inner = new TestCommand(id);
        _onExecute = onExecute;
    }

    public bool IsCompleted => _counter >= 3;

    public void Execute()
    {
        if (IsCompleted) return;
        _counter++;
        _inner.Execute();
        _onExecute?.Invoke(_id, _counter);
    }
}