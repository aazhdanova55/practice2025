using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System;
using System.Reflection;

public static class ClassCompiler
{
    public static Assembly CompileCalculator(string code)
    {
        var tree = SyntaxFactory.ParseSyntaxTree(code);
        var references = new[]
        {
            MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
            MetadataReference.CreateFromFile(typeof(ICalculator).Assembly.Location)
        };

        var compilation = CSharpCompilation.Create(
            "CalculatorAssembly",
            new[] { tree },
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        using var memoryStream = new MemoryStream();
        var result = compilation.Emit(memoryStream);
        if (!result.Success)
        {
            var errors = result.Diagnostics
                .Where(d => d.Severity == Microsoft.CodeAnalysis.DiagnosticSeverity.Error)
                .Select(d => d.ToString());

            throw new InvalidOperationException(
                $"Ошибка компиляции:\n{string.Join("\n", errors)}");
        }
        memoryStream.Position = 0;
        return Assembly.Load(memoryStream.ToArray());
    }
}