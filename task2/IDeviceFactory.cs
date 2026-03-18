namespace Lab2_DesignPatterns.Task2_AbstractFactory
{
    interface IDeviceFactory
    {
        Laptop CreateLaptop();
        Smartphone CreateSmartphone();
        Netbook CreateNetbook();
        EBook CreateEBook();
    }
}