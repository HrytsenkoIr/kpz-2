using System;
using System.Collections.Generic;

public class Character
{
    public int Height { get; set; }
    public string Build { get; set; }
    public string HairColor { get; set; }
    public string EyeColor { get; set; }
    public string Clothes { get; set; }
    public List<string> Inventory { get; set; } = new List<string>();
    public List<string> GoodDeeds { get; set; } = new List<string>();
    public List<string> EvilDeeds { get; set; } = new List<string>();

    public void Print()
    {
        Console.WriteLine($"Height: {Height}, Build: {Build}, Hair: {HairColor}, Eyes: {EyeColor}, Clothes: {Clothes}");
        Console.WriteLine("Inventory: " + (Inventory.Count > 0 ? string.Join(", ", Inventory) : "None"));
        if (GoodDeeds.Count > 0)
            Console.WriteLine("Good deeds: " + string.Join(", ", GoodDeeds));
        if (EvilDeeds.Count > 0)
            Console.WriteLine("Evil deeds: " + string.Join(", ", EvilDeeds));
    }
}