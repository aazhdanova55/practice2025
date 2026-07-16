using Xunit;
using System;
using System.Threading;
using task17;

namespace task18tests;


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


public class SchedulerTests
{

    [Fact]
    public void RoundRobinScheduler_ReturnsCommandsInCorrectOrder()
    {
        var scheduler = new RoundRobinScheduler();

        var a = new TestCommand(() => { });
        var b = new TestCommand(() => { });
        var c = new TestCommand(() => { });


        scheduler.Add(a);
        scheduler.Add(b);
        scheduler.Add(c);


        Assert.Same(a, scheduler.Select());
        Assert.Same(b, scheduler.Select());
        Assert.Same(c, scheduler.Select());

        Assert.Same(a, scheduler.Select());
        Assert.Same(b, scheduler.Select());
        Assert.Same(c, scheduler.Select());
    }


    [Fact]
    public void ServerThread_ExecutesCommandsFromScheduler()
    {
        var scheduler = new RoundRobinScheduler();

        int counter = 0;


        scheduler.Add(
            new TestCommand(() =>
            {
                Interlocked.Increment(ref counter);
            })
        );


        var server = new ServerThread(scheduler);

        server.Start();


        Thread.Sleep(100);


        Assert.True(counter > 0);


        // останавливаем поток
        scheduler.Add(new HardStopCommand(server));
    }


    [Fact]
    public void ServerThread_ExecutesCommandsFromQueue()
    {
        var scheduler = new RoundRobinScheduler();

        int counter = 0;


        var server = new ServerThread(scheduler);

        server.Start();


        server.Add(
            new TestCommand(() =>
            {
                Interlocked.Increment(ref counter);
            })
        );


        Thread.Sleep(100);


        Assert.Equal(1, counter);


        server.Add(new HardStopCommand(server));
    }


    [Fact]
    public void HardStop_StopsThreadImmediately()
    {
        var scheduler = new RoundRobinScheduler();

        var server = new ServerThread(scheduler);

        int counter = 0;


        server.Start();


        server.Add(new TestCommand(() =>
        {
            Interlocked.Increment(ref counter);
        }));


        server.Add(new HardStopCommand(server));


        server.Add(new TestCommand(() =>
        {
            Interlocked.Increment(ref counter);
        }));


        Thread.Sleep(100);


        Assert.Equal(1, counter);
    }


    [Fact]
    public void SoftStop_WaitsUntilQueueIsEmpty()
    {
        var scheduler = new RoundRobinScheduler();

        var server = new ServerThread(scheduler);

        int counter = 0;


        server.Start();


        for (int i = 0; i < 5; i++)
        {
            server.Add(
                new TestCommand(() =>
                {
                    Interlocked.Increment(ref counter);
                })
            );
        }


        server.Add(new SoftStopCommand(server));


        Thread.Sleep(100);


        Assert.Equal(5, counter);
    }


    [Fact]
    public void HardStop_FromWrongThread_ThrowsException()
    {
        var scheduler = new RoundRobinScheduler();

        var server = new ServerThread(scheduler);

        var command = new HardStopCommand(server);


        Assert.Throws<InvalidOperationException>(
            () => command.Execute()
        );
    }


    [Fact]
    public void SoftStop_FromWrongThread_ThrowsException()
    {
        var scheduler = new RoundRobinScheduler();

        var server = new ServerThread(scheduler);

        var command = new SoftStopCommand(server);


        Assert.Throws<InvalidOperationException>(
            () => command.Execute()
        );
    }
}