using System;
using System.Threading;

namespace task14;
public static class DefiniteIntegral
{
    public static double Solve(double a, double b, Func<double, double> function, double step, int threadsNumber)
    {
        double result = 0;

        double length = (b - a) / threadsNumber;

        Barrier barrier = new Barrier(threadsNumber+1);

        for (int i = 0; i < threadsNumber; i++)
        {
            double left = a + i * length;
            double right = a + (i + 1) * length;

            Thread thread = new Thread(() =>
            {
                double sum = 0;

                for (double j = left; j < right; j += step)
                {
                    sum += (function(j) + function(j + step)) * step / 2;
                }

                double newResuit, oldResuit;
                do
                {
                    oldResuit = result;
                    newResuit = oldResuit + sum;
                }
                while (Interlocked.CompareExchange(ref result, newResuit,oldResuit) != oldResuit);

                barrier.SignalAndWait();
            });
            thread.Start();
        }

        barrier.SignalAndWait();
        return result;
    }
    public static double SolveSingle(
        double a,
        double b,
        Func<double, double> function,
        double step)
    {
        double sum = 0;

        for (double x = a; x < b;)
        {
            double next = Math.Min(x + step, b);

            sum += (function(x) + function(next)) * (next - x) / 2;

            x = next;
        }

        return sum;
    }
}