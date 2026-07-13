using System.Collections.Concurrent;
using System.Threading;

namespace task17;

public class ServerThread
{
    private readonly BlockingCollection<ICommand> _commands = new();
    private readonly Thread _thread;
    public Thread Thread => _thread;
    private volatile bool _softStop;
    private volatile bool _hardStop;

    public ServerThread()
    {
        _thread = new Thread(Run);
    }

    public void Start()
    {
        _thread.Start();
    }

    public void Add(ICommand command)
    {
        _commands.Add(command);
    }
    public void SoftStop()
    {
        if (Thread.CurrentThread != _thread)
            throw new InvalidOperationException("SoftStop остановить поток можно только из самого потока.");

        _softStop = true;
    }
    public void HardStop()
    {
        if (Thread.CurrentThread != _thread)
            throw new InvalidOperationException("HardStop остановить поток можно только из самого потока.");

        _hardStop = true;
    }

    private void Run()
    {
        while (true)
        {
            if (_hardStop)
                break;

            ICommand command = _commands.Take();

            try
            {
                command.Execute();
            }
            catch (Exception ex)
            {
                ExceptionHandler.Handle(command, ex);
            }

            if (_softStop && _commands.Count == 0)
                break;
        }
    }
}