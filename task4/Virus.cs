using System;
using System.Collections.Generic;

public class Virus
{
    public string Name { get; set; }
    public string Species { get; set; }
    public int Age { get; set; }
    public double Weight { get; set; }
    public List<Virus> Children { get; set; } = new List<Virus>();

    public Virus(string name, string species, int age, double weight)
    {
        Name = name;
        Species = species;
        Age = age;
        Weight = weight;
    }

    public void AddChild(Virus child)
    {
        Children.Add(child);
    }

    public Virus Clone()
    {
        Virus clone = new Virus(this.Name, this.Species, this.Age, this.Weight);

        foreach (var child in this.Children)
        {
            clone.AddChild(child.Clone());
        }

        return clone;
    }

    public void Print(string indent = "")
    {
        Console.WriteLine($"{indent}Virus: {Name}, Species: {Species}, Age: {Age}, Weight: {Weight}");
        foreach (var child in Children)
        {
            child.Print(indent + "  ");
        }
    }
}