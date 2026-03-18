namespace Lab2_DesignPatterns.Task2_AbstractFactory
{
    class Laptop
    {
        public string Brand { get; }
        public Laptop(string brand) { Brand = brand; }
        public void ShowInfo() => Console.WriteLine($"{Brand} Laptop");
    }

    class Smartphone
    {
        public string Brand { get; }
        public Smartphone(string brand) { Brand = brand; }
        public void ShowInfo() => Console.WriteLine($"{Brand} Smartphone");
    }

    class Netbook
    {
        public string Brand { get; }
        public Netbook(string brand) { Brand = brand; }
        public void ShowInfo() => Console.WriteLine($"{Brand} Netbook");
    }

    class EBook
    {
        public string Brand { get; }
        public EBook(string brand) { Brand = brand; }
        public void ShowInfo() => Console.WriteLine($"{Brand} EBook");
    }
}