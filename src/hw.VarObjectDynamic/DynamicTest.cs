using System;

class DynamicTest1
{
    static void Main()
    {
        dynamic a;
        a = 10;
        Console.WriteLine("a = " + a);
        Console.ReadKey(true);
    }
}

class DynamicTest2
{
    static void Main()
    {
        dynamic a = 5;
        Console.WriteLine("a=" + a);

        dynamic b = "bbb";
        Console.WriteLine("b=" + b);

        dynamic c = a;
        Console.WriteLine("c=" + c);

        dynamic d = "aaa";
        Console.WriteLine("d=" + d);

        d = 10;
        Console.WriteLine("d=" + d);

        Console.ReadKey(true);
    }
}

class DynamicTest3
{
    static void Main()
    {
        dynamic a = 5;
        a = 10;
        Console.WriteLine("a=" + a);

        a = "aaa";
        Console.WriteLine("a=" + a);

        a = 3.1;
        Console.WriteLine("a=" + a);

        Console.WriteLine("a.SomeMethod = " + a.SomeMethod());
        Console.ReadKey(true);
    }
}

class DynamicTest4
{
    static void Main()
    {
        dynamic a = new { Name = "Ivan", Age = 17 };
        Console.WriteLine("a.Name=" + a.Name);
        Console.ReadKey(true);
    }
}

class DynamicTest5
{
    static void Main()
    {
        dynamic a = 2;
        a += 4;
        Console.WriteLine("a=" + a);
        Console.ReadKey(true);
    }
}