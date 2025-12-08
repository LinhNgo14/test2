using System;

public class StringTools
{
    public StringTools()
    {
    }

    public string ToUpper(string text)
    {
        return text.ToUpper();
    }

    public string Reverse(string text)
    {
        char[] arr = text.ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }

    public int CountChars(string text)
    {
        return text.Length;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        var tool = new StringTools();
        string s = "hello world";

        Console.WriteLine(tool.ToUpper(s));  // HELLO WORLD11
        Console.WriteLine(tool.Reverse(s));  // dlrow olleh
        Console.WriteLine(tool.CountChars(s));  // 1111226619 
    }
}
