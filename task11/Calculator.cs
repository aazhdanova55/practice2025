using System.Reflection;
public static class Calculator
{
    public static ICalculator Create()
    {
        string code = @"public class Calculator: ICalculator
{
    public int Add(int a, int b) => a + b;
    public int Minus(int a, int b) => a - b;
    public int Mul(int a, int b) => a * b;
    public int Div(int a, int b) => a / b;
}";

        Assembly assembly = ClassCompiler.CompileCalculator(code);
        Type type = assembly.GetType("Calculator");
        return (ICalculator)Activator.CreateInstance(type)!;
    }
}