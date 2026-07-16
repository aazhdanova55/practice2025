using System.Threading;

namespace task17;

public class HardStopCommand : ICommand
{
    private readonly ServerThread _server;  

    public HardStopCommand(ServerThread server)  
    {
        _server = server;
    }

    public void Execute()
    {
        if (Thread.CurrentThread != _server.Thread)
            throw new InvalidOperationException("HardStop остановить поток можно только из самого потока.");

        _server.HardStop();
    }
}
