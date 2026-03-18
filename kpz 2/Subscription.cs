namespace Lab2_DesignPatterns.Task1_FactoryMethod;

abstract class Subscription
{
    public double MonthlyFee { get; protected set; }
    public int MinPeriodMonths { get; protected set; }
    public List<string> Features { get; protected set; } = new();

    public void AddFeature(string feature)
    {
        Features.Add(feature);
    }

    public void ApplyDiscount(double percent)
    {
        MonthlyFee -= MonthlyFee * percent / 100;
    }

    public void ChangeMinPeriod(int months)
    {
        MinPeriodMonths = months;
    }

    public abstract void Describe();
}