using System.Threading;

namespace task17;

public class SoftStopCommand : ICommand
{
    private readonly ServerThread _server;  

    public SoftStopCommand(ServerThread server) 
    {
        _server = server;
    }

    public void Execute()
    {
        if (Thread.CurrentThread != _server.Thread)
            throw new InvalidOperationException("SoftStop остановить поток можно только из самого потока.");

        _server.SoftStop();
    }
}