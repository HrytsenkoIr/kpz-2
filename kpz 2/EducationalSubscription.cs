namespace Lab2_DesignPatterns.Task1_FactoryMethod;

class EducationalSubscription : Subscription
{
    public EducationalSubscription()
    {
        MonthlyFee = 3.99;
        MinPeriodMonths = 3;
        Features = new List<string> { "Educational Channels", "HD Quality", "2 Screens", "Offline Download" };
    }
    public override void Describe() =>
        Console.WriteLine($"  Educational | Fee: ${MonthlyFee}/mo | Min: {MinPeriodMonths} month(s) | Features: {string.Join(", ", Features)}");
}