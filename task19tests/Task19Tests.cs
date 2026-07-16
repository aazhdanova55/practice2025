using Xunit;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using task17;

namespace task19tests;

public class Task19Tests
{

    [Fact]
    public void FiveCommands_ExecutedThreeTimes_Total15Calls()
    {
        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);
        var callCount = 0;
        for (int i = 0; i < 5; i++)
        {
            scheduler.Add(new TestCommandWrapper(i, (id, counter) =>
            {
                Interlocked.Increment(ref callCount);
            }));
        }

        server.Start();
        Thread.Sleep(500);
        scheduler.Add(new HardStopCommand(server));
        Thread.Sleep(100);

        Assert.Equal(15, callCount);
    }

    [Fact]
    public void EachCommand_ExecutedExactlyThreeTimes()
    {

        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);
        var counters = new int[5];

        for (int i = 0; i < 5; i++)
        {
            int id = i;
            scheduler.Add(new TestCommandWrapper(i, (id2, counter) =>
            {
                Interlocked.Increment(ref counters[id]);
            }));
        }

        server.Start();
        Thread.Sleep(500);
        scheduler.Add(new HardStopCommand(server));
        Thread.Sleep(100);

        for (int i = 0; i < 5; i++)
        {
            Assert.Equal(3, counters[i]);
        }
    }

    [Fact]
    public void ExecutionOrder_RoundRobin()
    {

        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);
        var order = new List<int>();

        for (int i = 0; i < 5; i++)
        {
            scheduler.Add(new TestCommandWrapper(i, (id, counter) =>
            {
                lock (order)
                {
                    order.Add(id);
                }
            }));
        }

        server.Start();
        Thread.Sleep(500);
        scheduler.Add(new HardStopCommand(server));
        Thread.Sleep(100);

        Assert.Equal(15, order.Count);
        Assert.Equal(0, order[0]);
        Assert.Equal(1, order[1]);
        Assert.Equal(2, order[2]);
        Assert.Equal(3, order[3]);
        Assert.Equal(4, order[4]);
        Assert.Equal(0, order[5]);
        Assert.Equal(1, order[6]);
        Assert.Equal(2, order[7]);
        Assert.Equal(3, order[8]);
        Assert.Equal(4, order[9]);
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