class Program
{
    static void Main(string[] args)
    {
        CharacterDirector director = new CharacterDirector();

        Character hero = director.CreateHero();
        Character enemy = director.CreateEnemy();

        Console.WriteLine("Hero:");
        hero.Print();

        Console.WriteLine("\nEnemy:");
        enemy.Print();
    }
}