namespace Lab2_DesignPatterns.Task2_AbstractFactory
{
    class IProneFactory : IDeviceFactory
    {
        public Laptop CreateLaptop() => new Laptop("IProne");
        public Smartphone CreateSmartphone() => new Smartphone("IProne");
        public Netbook CreateNetbook() => new Netbook("IProne");
        public EBook CreateEBook() => new EBook("IProne");
    }
}