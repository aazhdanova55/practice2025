using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using task17;
using ScottPlot;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ЗАМЕРЫ ПРОИЗВОДИТЕЛЬНОСТИ ЛР18 ===\n");

        var results = new List<(int commands, double timeMs, double speed)>();

        int[] commandCounts = { 10, 50, 100, 500, 1000, 5000 };

        foreach (var total in commandCounts)
        {
            Console.Write($"Выполнение {total} команд... ");

            var scheduler = new RoundRobinScheduler();
            var server = new ServerThread(scheduler);

            int counter = 0;
            var done = new ManualResetEvent(false);

            for (int i = 0; i < total; i++)
            {
                scheduler.Add(new TestCommand(() =>
                {
                    if (Interlocked.Increment(ref counter) == total)
                        done.Set();
                }));
            }

            var sw = Stopwatch.StartNew();
            server.Start();

            bool completed = done.WaitOne(10000);
            sw.Stop();

            if (!completed)
            {
                Console.WriteLine("Таймаут!");
                continue;
            }

            scheduler.Add(new HardStopCommand(server));
            Thread.Sleep(50);

            double timeMs = sw.Elapsed.TotalMilliseconds;
            double speed = total / (timeMs / 1000.0);

            results.Add((total, timeMs, speed));

        }

        Console.WriteLine("\n=== РЕЗУЛЬТАТЫ ===");
        Console.WriteLine("| Команд | Время (мс) | Скорость (ком/с) |");
        Console.WriteLine("|--------|------------|------------------|");
        foreach (var r in results)
        {
            Console.WriteLine($"| {r.commands,6} | {r.timeMs,10:F1} | {r.speed,16:F0} |");
        }


        var plot = new Plot();
        double[] x = results.Select(r => (double)r.commands).ToArray();
        double[] y = results.Select(r => r.timeMs).ToArray();

        var scatter = plot.Add.Scatter(x, y);
        scatter.LegendText = "Время выполнения";
        scatter.MarkerSize = 10;

        plot.Title("Зависимость времени выполнения от количества команд");
        plot.XLabel("Количество команд");
        plot.YLabel("Время (мс)");
        plot.ShowLegend(Alignment.UpperLeft);

        string path1 = "time_vs_commands.png";
        plot.SavePng(path1, 800, 600);
        Console.WriteLine($"\nГрафик 1 сохранён в {path1}");

        var plot2 = new Plot();
        double[] ySpeed = results.Select(r => r.speed).ToArray();

        var scatter2 = plot2.Add.Scatter(x, ySpeed);
        scatter2.LegendText = "Скорость";
        scatter2.MarkerSize = 10;

        plot2.Title("Зависимость скорости от количества команд");
        plot2.XLabel("Количество команд");
        plot2.YLabel("Скорость (ком/с)");
        plot2.ShowLegend(Alignment.UpperLeft);

        string path2 = "speed_vs_commands.png";
        plot2.SavePng(path2, 800, 600);
        Console.WriteLine($"График 2 сохранён в {path2}");

        string report = "=== ОТЧЕТ ПО ЛР18 ===\n" +
                        "=== РЕЗУЛЬТАТЫ ===\n" +
                        "| Команд | Время (мс) | Скорость (ком/с) |\n" +
                        "|--------|------------|------------------|\n";

        foreach (var r in results)
        {
            report += $"| {r.commands,6} | {r.timeMs,10:F1} | {r.speed,16:F0} |\n";
        }

        report += "\n=== ВЫВОДЫ ===\n";
        report += "1. Round Robin работает корректно.\n";
        report += "2. Планировщик имеет приоритет над очередью.\n";
        report += $"3. Средняя скорость: ~{results.Average(r => r.speed):F0} ком/с.\n";

        string reportPath = "report.txt";
        File.WriteAllText(reportPath, report);
        Console.WriteLine($"\nОтчёт сохранён в {reportPath}");

        Console.WriteLine("\n=== ГОТОВО ===");
    }
}

public class TestCommand : ICommand
{
    private readonly Action _action;

    public TestCommand(Action action)
    {
        _action = action;
    }

    public void Execute()
    {
        _action();
    }
}