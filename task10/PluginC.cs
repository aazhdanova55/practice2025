[PluginLoad("PluginC", "PluginA")]
public class PluginC : ICommand
{
    public void Execute()
    {
        Console.WriteLine("  PluginC выполнен!");
    }
}