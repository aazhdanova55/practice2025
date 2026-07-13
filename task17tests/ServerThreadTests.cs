using Xunit;
using System;
using System.Threading;
using task17;

namespace task17tests;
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
public class ServerThreadTests
{
    [Fact]
    public void HardStop_StopsImmediately()
    {
        var server = new ServerThread();
        server.Start();
        var k= 0;

        server.Add(new TestCommand(() => { k++; }));
        server.Add(new HardStopCommand(server));
        server.Add(new TestCommand(() => { k++; }));
        Thread.Sleep(50);
        Assert.Equal(1, k);
    }
    [Fact]
    public void SoftStop_WaitsForAllCommands()
    {
        var server = new ServerThread();
        server.Start();
        var k = 0;

        for (int i = 0; i < 3; i++)
            server.Add(new TestCommand(() => { k++; }));
        server.Add(new SoftStopCommand(server));
        server.Add(new TestCommand(() => { k++; }));
        server.Add(new TestCommand(() => { k++; }));
        Thread.Sleep(50);
        Assert.Equal(5, k);
    }
    [Fact]
    public void HardStop_FromWrongThread_ThrowsException()
    {
        var server = new ServerThread();
        var command = new HardStopCommand(server);

        var exception = Assert.Throws<InvalidOperationException>(() => command.Execute());
        Assert.Equal("HardStop остановить поток можно только из самого потока.", exception.Message);
    }
    [Fact]
    public void SoftStop_FromWrongThread_ThrowsException()
    {
        var server = new ServerThread();
        var command = new SoftStopCommand(server);

        var exception = Assert.Throws<InvalidOperationException>(() => command.Execute());
        Assert.Equal("SoftStop остановить поток можно только из самого потока.", exception.Message);
        
    }
}