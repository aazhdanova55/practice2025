using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using task14;
using ScottPlot;

class Program
{
    static void Main(string[] args)
    {
        double[] steps = { 1e-1, 1e-2, 1e-3, 1e-4, 1e-5, 1e-6 };
        Console.WriteLine("=== Подбор шага ===");
        double bestStep = steps[^1];
        double finalError = 0;

        foreach (double step in steps)
        {
            double result = DefiniteIntegral.Solve(-100, 100, Math.Sin, step, 8);
            double error = Math.Abs(result);
            Console.WriteLine($"Шаг = {step:E}, результат = {result}");

            if (error < 1e-4)
            {
                bestStep = step;
                finalError = error;
                break;
            }
        }
        Console.WriteLine($"\nВыбранный шаг: {bestStep:E} (ошибка: {finalError:E})\n");

        Console.WriteLine("=== Измерение времени ===");
        int[] threadCounts = { 1, 2, 4, 8, 12, 16 };
        var results = new System.Collections.Generic.List<(int Threads, double AvgTime)>();
        int count = 5; 

        foreach (int threads in threadCounts)
        {
            double time = 0;

            for (int i = 0; i < count; i++)
            {
                Stopwatch sw = Stopwatch.StartNew();
                DefiniteIntegral.Solve(-100, 100, Math.Sin, bestStep, threads);
                sw.Stop();
                time += sw.Elapsed.TotalMilliseconds;
            }

            double avgTime = time / count;
            results.Add((threads, avgTime));
            Console.WriteLine($"{threads,2} потоков : {avgTime:F2} мс");
        }
        Console.WriteLine();

        Console.WriteLine("=== Однопоточная версия (без потоков) ===");
        double singleTime = 0;

        for (int i = 0; i < count; i++)
        {
            Stopwatch sw = Stopwatch.StartNew();
            DefiniteIntegral.SolveSingle(-100, 100, Math.Sin, bestStep);
            sw.Stop();
            singleTime += sw.Elapsed.TotalMilliseconds;
        }
        double singleAvgTime = singleTime / count;
        Console.WriteLine($"Среднее время: {singleAvgTime:F2} мс\n");

        var best = results.OrderBy(r => r.AvgTime).First();
        double speedup = singleAvgTime / best.AvgTime;
        double percentFaster = (speedup - 1) * 100;

        var graph = new Plot();
        double[] x = results.Select(r => r.AvgTime).ToArray();        
        double[] y = results.Select(r => (double)r.Threads).ToArray(); 

        var point = graph.Add.Scatter(x, y);
        point.Label = "Зависимость времени от потоков";
        point.MarkerSize = 10;

        graph.Title($"Зависимость времени от числа потоков\n(шаг = {bestStep:E})");
        graph.XLabel("Время (мс)");
        graph.YLabel("Количество потоков");
        graph.ShowLegend(Alignment.UpperRight);

        string graphPath = "performance.png";
        graph.SavePng(graphPath, 800, 600);
        Console.WriteLine($"График сохранён в {graphPath}");

        string text = $"=== ОТЧЕТ ПО ЗАДАНИЮ 15 ===\n" +
                        $"Функция: sin(x)\n" +
                        $"Отрезок: [-100, 100]\n" +
                        $"Требуемая точность: 1e-4\n" +
                        $"Подобранный шаг: {bestStep:E} (ошибка: {finalError:E})\n\n" +
                        $"Результаты замеров (многопоточная версия):\n";
        foreach (var r in results)
            text += $"  {r.Threads,2} потоков : {r.AvgTime:F2} мс\n";

        text += $"\nОднопоточная версия:\n" +
                  $"  Среднее время: {singleAvgTime:F2} мс\n\n" +
                  $"СРАВНЕНИЕ\n" +
                  $"Оптимальное число потоков: {best.Threads}\n" +
                  $"Минимальное время: {best.AvgTime:F2} мс\n" +
                  $"Быстрее на: {percentFaster:F1}%\n";

        if (percentFaster >= 15)
            text += $"\nУсловие выполнено: многопоточная версия быстрее на {percentFaster:F1}% (≥ 15%)";
        else
            text += $"\nУсловие НЕ выполнено: многопоточная версия быстрее на {percentFaster:F1}% (< 15%)";

        string textPath = "result.txt";
        File.WriteAllText(textPath, text);
        Console.WriteLine($"Отчет сохранён в {textPath}");

        Console.WriteLine("\n=== ИТОГОВЫЙ РЕЗУЛЬТАТ ===");
        Console.WriteLine($"Оптимальный шаг: {bestStep:E}");
        Console.WriteLine($"Оптимальное число потоков: {best.Threads}");
        Console.WriteLine($"Время выполнения: {best.AvgTime:F2} мс");
        Console.WriteLine($"Быстрее на {percentFaster:F1}%");
    }
}