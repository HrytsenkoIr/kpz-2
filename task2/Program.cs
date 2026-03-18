using Lab2_DesignPatterns.Task2_AbstractFactory;

class Program
{
    static void Main()
    {
        List<IDeviceFactory> factories = new()
        {
            new IProneFactory(),
            new KiaomiFactory(),
            new BalaxyFactory()
        };

        foreach (var factory in factories)
        {
            Console.WriteLine($"\nDevices produced by {factory.GetType().Name}:");
            factory.CreateLaptop().ShowInfo();
            factory.CreateSmartphone().ShowInfo();
            factory.CreateNetbook().ShowInfo();
            factory.CreateEBook().ShowInfo();
        }
    }
}