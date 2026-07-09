using System;
using System.Reflection;
using System.Collections.Generic;
using System.Linq;

public class ClassAnalyzer
{
    private Type _type;
    public ClassAnalyzer(Type type)
    {
        if (type == null)
            throw new ArgumentNullException(nameof(type), "type не может быть null");
        _type = type;
    }
    public IEnumerable<string> GetPublicMethods()
    {
        return _type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                    .Select(x => x.Name);
    }
    public IEnumerable<string> GetMethodParams(string methodName)
    {
        if (methodName == null)
            throw new ArgumentNullException(nameof(methodName), "methodName не может быть null");
        var method = _type.GetMethod(methodName);
        if (method == null)
            return Enumerable.Empty<string>();

        var result = new List<string>();
        result.Add(method.ReturnType.Name); 
        result.AddRange(method.GetParameters().Select(x => $"{x.ParameterType.Name} {x.Name}"));
        return result;
    }
    public IEnumerable<string> GetAllFields()
    {
        return _type.GetFields(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)
                    .Select(x => x.Name);
    }
    public IEnumerable<string> GetProperties()
    {
        return _type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(x => x.Name);
    }
    public bool HasAttribute<T>() where T : Attribute
    {
        return _type.IsDefined(typeof(T), false);
    }
}
