using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;

public static class Reflector
{
    public static void WriteInfoToFile(string className, string filePath)
    {
        Type? type = Type.GetType(className);
        if (type == null) throw new Exception($"Type {className} not found");

        var info = new
        {
            Assembly = type.Assembly.FullName,
            HasPublicConstructors = type.GetConstructors().Any(c => c.IsPublic),
            Methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                         .Select(m => m.Name),
            Fields = type.GetFields().Select(f => f.Name),
            Properties = type.GetProperties().Select(p => p.Name),
            Interfaces = type.GetInterfaces().Select(i => i.Name)
        };

        File.WriteAllText(filePath, JsonSerializer.Serialize(info, new JsonSerializerOptions { WriteIndented = true }));
    }

    public static IEnumerable<string> GetPublicMethods(string className)
    {
        Type? type = Type.GetType(className);
        return type == null ? Enumerable.Empty<string>() :
            type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                .Select(m => m.Name);
    }

    public static IEnumerable<string> GetFieldsAndProperties(string className)
    {
        Type? type = Type.GetType(className);
        if (type == null) return Enumerable.Empty<string>();

        var fields = type.GetFields().Select(f => $"Field: {f.Name}");
        var props = type.GetProperties().Select(p => $"Property: {p.Name}");
        return fields.Concat(props);
    }

    public static IEnumerable<string> GetInterfaces(string className)
    {
        Type? type = Type.GetType(className);
        return type == null ? Enumerable.Empty<string>() :
            type.GetInterfaces().Select(i => i.Name);
    }

    public static IEnumerable<string> GetMethodsWithParameterType(string className, string parameterTypeName)
    {
        Type? type = Type.GetType(className);
        Type? paramType = Type.GetType(parameterTypeName);
        if (type == null || paramType == null) return Enumerable.Empty<string>();

        return type.GetMethods()
                   .Where(m => m.GetParameters().Any(p => p.ParameterType == paramType))
                   .Select(m => m.Name);
    }

    public static object? Invoke(object obj, string methodName, object[] parameters)
    {
        MethodInfo? method = obj.GetType().GetMethod(methodName);
        if (method == null) throw new Exception("Method not found");
        return method.Invoke(obj, parameters);
    }

    public static object?[] GenerateParameters(ParameterInfo[] paramInfos)
    {
        Random rnd = new Random();
        var list = new List<object?>();

        foreach (var p in paramInfos)
        {
            if (p.ParameterType == typeof(int)) list.Add(rnd.Next(1, 100));
            else if (p.ParameterType == typeof(double)) list.Add(rnd.NextDouble() * 100);
            else if (p.ParameterType == typeof(string)) list.Add("generated_string");
            else list.Add(null);
        }
        return list.ToArray();
    }

    public static T Create<T>() where T : class
    {
        var ctor = typeof(T).GetConstructors().FirstOrDefault();
        if (ctor == null) throw new Exception("No public constructors");

        var parameters = ctor.GetParameters();
        var generated = GenerateParameters(parameters);
        return (T)ctor.Invoke(generated);
    }
}

// Пример классов для демонстрации
public class SampleA
{
    public int X { get; set; }
    public SampleA() { X = 42; }
    public SampleA(int x) { X = x; }
    public void Print(string msg) => Console.WriteLine($"A: {msg}");
}

public class SampleB
{
    public double Value;
    public SampleB(double v) { Value = v; }
    public double Multiply(int n) => Value * n;
}

// Демонстрация
public class Demo
{
    public static void Main()
    {
        string path = "reflector_output.json";
        Reflector.WriteInfoToFile(typeof(SampleA).FullName!, path);

        var methods = Reflector.GetPublicMethods(typeof(SampleB).FullName!);
        foreach (var m in methods) Console.WriteLine(m);

        var obj = new SampleB(5.5);
        var result = Reflector.Invoke(obj, "Multiply", new object[] { 3 });
        Console.WriteLine(result);

        var created = Reflector.Create<SampleA>();
        Console.WriteLine(created.X);
    }
}
