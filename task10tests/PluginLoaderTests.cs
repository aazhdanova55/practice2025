using System;
using System.IO;
using Xunit;

public class PluginLoaderTests
{
    [Fact]
    public void PluginLoader_ShouldExecuteInCorrectOrder()
    {
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        var loader = new PluginLoader();
        loader.LoadPlugins(".");

        var output = stringWriter.ToString();

        var bPos = output.IndexOf("PluginB выполнен!");
        var aPos = output.IndexOf("PluginA выполнен!");
        var cPos = output.IndexOf("PluginC выполнен!");

        Assert.True(bPos < aPos, "PluginB должен быть до PluginA");
        Assert.True(aPos < cPos, "PluginA должен быть до PluginC");

        Console.SetOut(new StreamWriter(Console.OpenStandardOutput()));
    }
    [Fact]
    public void PluginLoader_ShouldFindAllPlugins()
    {
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        var loader = new PluginLoader();
        loader.LoadPlugins(".");

        var output = stringWriter.ToString();

        Assert.Contains("PluginB выполнен!", output);
        Assert.Contains("PluginA выполнен!", output);
        Assert.Contains("PluginC выполнен!", output);
        
        Console.SetOut(new StreamWriter(Console.OpenStandardOutput()));
    }
    [Fact]
    public void PluginLoader_ShouldHandleMissingFolder()
    {
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        var loader = new PluginLoader();
        loader.LoadPlugins("/лалала");

        var output = stringWriter.ToString();

        Assert.Contains("Папка не найдена", output);

        Console.SetOut(new StreamWriter(Console.OpenStandardOutput()));
    }
}