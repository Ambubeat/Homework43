using System;
using System.Diagnostics;

public class Play : IDisposable
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string Genre { get; set; }
    public int Year { get; set; }

    public Play(string title, string author, string genre, int year)
    {
        Title = title;
        Author = author;
        Genre = genre;
        Year = year;
    }

    public void Print()
    {
        Console.WriteLine($"{Title} | {Author} | {Genre} | {Year}");
    }

    public void Dispose()
    {
        Console.WriteLine($"Dispose Play: {Title}");
        GC.SuppressFinalize(this);
    }

    ~Play()
    {
        Console.WriteLine($"Destructor Play: {Title}");
    }
}

public enum ShopType
{
    Grocery,
    Household,
    Clothing,
    Shoes
}

public class Shop : IDisposable
{
    public string Name { get; set; }
    public string Address { get; set; }
    public ShopType Type { get; set; }

    public Shop(string name, string address, ShopType type)
    {
        Name = name;
        Address = address;
        Type = type;
    }

    public void Print()
    {
        Console.WriteLine($"{Name} | {Address} | {Type}");
    }

    public void Dispose()
    {
        Console.WriteLine($"Dispose Shop: {Name}");
        GC.SuppressFinalize(this);
    }

    ~Shop()
    {
        Console.WriteLine($"Destructor Shop: {Name}");
    }
}

public class MemoryAllocator : IDisposable
{
    private object[] data;

    public void Allocate(int size)
    {
        data = new object[size];
        for (int i = 0; i < size; i++)
            data[i] = new byte[100];
    }

    public void TestMemory()
    {
        var sw = Stopwatch.StartNew();

        Allocate(1_000_000);

        Console.WriteLine("Generation before GC: " + GC.GetGeneration(data));

        GC.Collect();
        GC.WaitForPendingFinalizers();

        Console.WriteLine("Generation after GC: " + GC.GetGeneration(data));

        sw.Stop();
        Console.WriteLine("Time: " + sw.ElapsedMilliseconds + " ms");
    }

    public void Dispose()
    {
        data = null;
        Console.WriteLine("MemoryAllocator Dispose");
        GC.SuppressFinalize(this);
    }

    ~MemoryAllocator()
    {
        Console.WriteLine("MemoryAllocator Destructor");
    }
}

class Program
{
    static void Main()
    {
        var play = new Play("Hamlet", "Shakespeare", "Tragedy", 1603);
        play.Print();
        play.Dispose();

        var shop = new Shop("ATB", "Odessa", ShopType.Grocery);
        shop.Print();
        shop.Dispose();

        var play2 = new Play("Romeo and Juliet", "Shakespeare", "Tragedy", 1597);
        play2.Print();
        play2 = null;
        GC.Collect();
        GC.WaitForPendingFinalizers();

        var shop2 = new Shop("Nike Store", "Odessa", ShopType.Clothing);
        shop2.Print();
        shop2 = null;
        GC.Collect();
        GC.WaitForPendingFinalizers();

        using (var allocator = new MemoryAllocator())
        {
            allocator.TestMemory();
        }
    }
}