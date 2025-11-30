using System;

class VarTest1
{
    static void Main()
    {
        var a;
        a = 10;
        Console.WriteLine("a = " + a);
        Console.ReadKey(true);
    }
}

class VarTest2
{
    static void Main()
    {
        var a = 5;
        Console.WriteLine("a=" + a);

        var b = "bbb";
        Console.WriteLine("b=" + b);

        var c = a;
        Console.WriteLine("c=" + c);

        var d = "aaa";
        Console.WriteLine("d=" + d);

        d = 10;
        Console.WriteLine("d=" + d);

        Console.ReadKey(true);
    }
}

class VarTest3
{
    static void Main()
    {
        var a;
        a = 10;
        Console.WriteLine("a= " + a);

        a = "aaa";
        Console.WriteLine("a= " + a);

        a = 3.1;
        Console.WriteLine("a= " + a);

        Console.WriteLine("a.SomeMethod = " + a.SomeMethod());
        Console.ReadKey(true);
    }
}

class VarTest4
{
    static void Main()
    {
        var a = new { Name = "Ivan", Age = 17 };
        Console.WriteLine("a.Name=" + a.Name);
        Console.ReadKey(true);
    }
}

class VarTest5
{
    static void Main()
    {
        var a = 2;
        a += 4;
        Console.WriteLine("a=" + a);
        Console.ReadKey(true);
    }
}