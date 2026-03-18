class Program
{
    static void Main(string[] args)
    {
        Virus parent = new Virus("Zloy virus", "Corona", 5, 2.5);

        Virus child1 = new Virus("Virus Jr", "Corona", 2, 1.0);
        Virus child2 = new Virus("Indian virus", "Corona", 3, 1.2);

        Virus grandchild1 = new Virus("Herpes", "Corona", 1, 0.5);
        Virus grandchild2 = new Virus("Nikita", "Corona", 1, 0.4);

        child1.AddChild(grandchild1);
        child2.AddChild(grandchild2);

        parent.AddChild(child1);
        parent.AddChild(child2);

        Console.WriteLine("Original Virus Family:");
        parent.Print();

        Virus clonedParent = parent.Clone();

        Console.WriteLine("\nCloned Virus Family:");
        clonedParent.Print();
    }
}