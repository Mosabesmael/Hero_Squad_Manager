namespace Hero_Squad_Manager;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

class Hero
{
    public string Name { get; set; }
    public int Level { get; set; }

    public Hero(string name, int level)
    {
        Name = name;
        Level = level;
    }
}

class Squad<T> : IEnumerable<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    
    public IEnumerator<T> GetEnumerator()
    {
        return items.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

class Program
{
    static void Main()
    {
        Squad<Hero> squad = new Squad<Hero>();

       
        squad.Add(new Hero("Batman", 80));
        squad.Add(new Hero("Superman", 100));
        squad.Add(new Hero("Flash", 45));
        squad.Add(new Hero("Ironman", 60));

       
        var strongHeroes = squad.Where(h => h.Level > 50);

        Console.WriteLine("Heroes with Level > 50:");
        foreach (var hero in strongHeroes)
        {
            Console.WriteLine($"{hero.Name} - {hero.Level}");
        }

        Console.WriteLine();

        
        var batman = squad.FirstOrDefault(delegate (Hero h)
        {
            return h.Name == "Batman";
        });

        Console.WriteLine("Searching for Batman:");
        if (batman != null)
        {
            Console.WriteLine($"{batman.Name} found with level {batman.Level}");
        }
        else
        {
            Console.WriteLine("Batman not found");
        }
    }
}
