using System;

class ObjectTest1
{
    static void Main()
    {
        object a;
        a = 10;
        Console.WriteLine("a = " + a);
        Console.ReadKey(true);
    }
}

class ObjectTest2
{
    static void Main()
    {
        object a = 5;
        Console.WriteLine("a=" + a);
        
        object b = "bbb";
        Console.WriteLine("b=" + b);
        
        object c = a;
        Console.WriteLine("c=" + c);
        
        object d = "aaa";
        Console.WriteLine("d=" + d);
        
        d = 10;
        Console.WriteLine("d=" + d);

        Console.ReadKey(true);
    }
}

class ObjectTest3
{
    static void Main()
    {
        object a;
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

class ObjectTest4
{
    static void Main()
    {
        object a = new { Name = "Ivan", Age = 17 };
        Console.WriteLine("a.Name=" + a.Name);
        Console.ReadKey(true);
    }
}

class ObjectTest5
{
    static void Main()
    {
        object a = 2;
        a += 4;
        Console.WriteLine("a=" + a);
        Console.ReadKey(true);
    }
}