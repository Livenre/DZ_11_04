using System;
using System.Reflection;
using System.Text;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
}

internal static class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var act = Activator.CreateInstance(typeof(Product));
        Type t = act.GetType();

        PropertyInfo? propName = t.GetProperty("Name");
        PropertyInfo? propPrice = t.GetProperty("Price");
        PropertyInfo? propId = t.GetProperty("Id");

        propId?.SetValue(act, 11);
        propName?.SetValue(act, "Laptop");
        propPrice?.SetValue(act, 153608.57);

        Console.WriteLine("Product:");
        Console.WriteLine($"Id: {propId?.GetValue(act)}");
        Console.WriteLine($"Name: {propName?.GetValue(act)}");
        Console.WriteLine($"Price: {propPrice?.GetValue(act)} грн");

    }
}
