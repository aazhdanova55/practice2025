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

        try
        {
            Assembly assembly = ClassCompiler.CompileCalculator(code);
            Type type = assembly.GetType("Calculator");
            
            if (type == null)
            {
                throw new InvalidOperationException("Тип Calculator не найден в сборке.");
            }

            return (ICalculator)Activator.CreateInstance(type)!;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Не удалось создать калькулятор: {ex.Message}", ex);
        }
    }
}