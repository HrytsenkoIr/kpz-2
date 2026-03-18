namespace Lab2_DesignPatterns.Task2_AbstractFactory
{
    class KiaomiFactory : IDeviceFactory
    {
        public Laptop CreateLaptop() => new Laptop("Kiaomi");
        public Smartphone CreateSmartphone() => new Smartphone("Kiaomi");
        public Netbook CreateNetbook() => new Netbook("Kiaomi");
        public EBook CreateEBook() => new EBook("Kiaomi");
    }
}