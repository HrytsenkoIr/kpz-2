namespace Lab2_DesignPatterns.Task2_AbstractFactory
{
    class BalaxyFactory : IDeviceFactory
    {
        public Laptop CreateLaptop() => new Laptop("Balaxy");
        public Smartphone CreateSmartphone() => new Smartphone("Balaxy");
        public Netbook CreateNetbook() => new Netbook("Balaxy");
        public EBook CreateEBook() => new EBook("Balaxy");
    }
}