using System;
using System.Collections.Generic;

class River
{
    public River(int id, string name)
    {
        Id = id;
        Name = name;
        Fish = new HashSet<string>();
        _fishCount = new Dictionary<string, int>();
    }
    
    public HashSet<string> Fish { get; private set; }
    public int Id { get; private set; }
    public string Name { get; private set; }
    public decimal Length { get; set; }
    
    private Dictionary<string, int> _fishCount;
    
    public void AddFish(string fishName)
    {
        if (Fish.Add(fishName))
        {
            _fishCount[fishName] = 1;
            return;
        }
        _fishCount[fishName] += 1;
    }
    
    public void WriteCountByFish(string fishName)
    {
        var fishCount = _fishCount.TryGetValue(fishName, out int count) ? count : 0;
        Console.WriteLine($"{fishName} - {fishCount}");
    }
}

class Test1
{
    static void Main()
    {
        var cities = new List<string>(10);
        cities.Add("New York");
        cities.Add("London");
        cities.Add("Chicago");
        //cities.Add(null);
        cities.Add("Chicago");
        cities.Add("Neyagama");
        cities.ForEach(city => Console.WriteLine(city));
        Console.ReadKey();
    }
}

class Test2
{
    static void Main()
    {
        var dnipro = new River(1, "Dnipro");
        dnipro.AddFish("Dorado");
        Console.WriteLine(dnipro.Id);
        Console.ReadKey();
    }
}

class Test3
{
    static void Main()
    {
        var cities = new List<string>(3);
        cities.Add("New York");
        cities.Add("London");
        cities.Add("Chicago");
        cities.Add("Chicago");
        cities.Add("Neyagama");
        var hashCities = new HashSet<string>(cities);
        Console.WriteLine(hashCities.Count);
        Console.ReadKey();
    }
}

class Test4
{
    static void Main()
    {
        var river = new River(1, "Dnipro");
        river.AddFish("Dorado");
        river.AddFish("Salmon");
        river.AddFish("Dorado");
        Console.ReadKey();
    }
}

class Test5
{
    static void Main()
    {
        var dictionary = new Dictionary<int, River>();
        var dnipro = new River(1, "Dnipro");
        dictionary[dnipro.Id] = dnipro;
        Console.WriteLine(dictionary[1]);
        Console.ReadKey();
    }
}

class Test6
{
    static void Main()
    {
        var dictionary = new Dictionary<int, River>();
        var dnipro = new River(1, "Dnipro");
        dictionary[dnipro.Id] = dnipro;
        Console.WriteLine(dictionary[2]);
        Console.ReadKey();
    }
}

class Test7
{
    static void Main()
    {
        var dictionary = new Dictionary<int, River>();
        var dnipro = new River(1, "Dnipro");
        dictionary.Add(dnipro.Id, dnipro);
        dictionary[dnipro.Id] = dnipro;
        Console.WriteLine(dictionary.Count);
        Console.ReadKey();
    }
}

class Test8
{
    static void Main()
    {
        var dictionary = new Dictionary<int, River>();
        var dnipro = new River(1, "Dnipro");
        dictionary[dnipro.Id] = dnipro;
        dictionary.Add(dnipro.Id, dnipro);
        Console.WriteLine(dictionary.Count);
        Console.ReadKey();
    }
}

class Test9
{
    static void Main()
    {
        var river = new River(1, "Dnipro");
        river.AddFish("Dorado");
        river.AddFish("Salmon");
        river.AddFish("Dorado");
        river.WriteCountByFish("Dorado");
        river.WriteCountByFish("Salmon");
        river.WriteCountByFish("Snapper");
        Console.ReadKey();
    }
}