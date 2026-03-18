namespace Lab2_DesignPatterns.Task1_FactoryMethod;

class DomesticSubscription : Subscription
{
    public DomesticSubscription()
    {
        MonthlyFee = 5.99;
        MinPeriodMonths = 1;
        Features = new List<string> { "UA Channels", "SD Quality", "1 Screen" };
    }
    public override void Describe() =>
        Console.WriteLine($"  Domestic  |  Fee: ${MonthlyFee}/mo | Min: {MinPeriodMonths} month(s) | Features: {string.Join(", ", Features)}");
}