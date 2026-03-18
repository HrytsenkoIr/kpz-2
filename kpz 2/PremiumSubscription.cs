namespace Lab2_DesignPatterns.Task1_FactoryMethod;

class PremiumSubscription : Subscription
{
    public PremiumSubscription()
    {
        MonthlyFee = 14.99;
        MinPeriodMonths = 1;
        Features = new List<string> { "All Channels", "4K Quality", "5 Screens", "Offline Download", "Early Access" };
    }
    public override void Describe() =>
        Console.WriteLine($"  Premium   |  Fee: ${MonthlyFee}/mo | Min: {MinPeriodMonths} month(s) | Features: {string.Join(", ", Features)}");
}