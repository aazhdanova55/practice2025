using System.Collections.Generic;
namespace task17;
public class RoundRobinScheduler : IScheduler
{
    private readonly Queue<ICommand> _commands = new();

    public bool HasCommand()
    {
        lock (_commands)
        {
            return _commands.Count > 0;
        }
    }
    public void Add(ICommand command)
    {
        if (command == null)
            throw new ArgumentNullException(nameof(command));

        lock (_commands)
        {
            _commands.Enqueue(command);
        }
    }

    public ICommand Select()
    {
        lock (_commands)
        {
            if (_commands.Count == 0)
                throw new InvalidOperationException(
                    "Планировщик не содержит команд.");

            ICommand command = _commands.Dequeue();
            if (command is ILongRunningCommand longCmd && longCmd.IsCompleted)
            {
                return command; 
            }
            _commands.Enqueue(command);

            return command;
        }
    }
}