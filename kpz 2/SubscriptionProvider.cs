namespace Lab2_DesignPatterns.Task1_FactoryMethod;

abstract class SubscriptionProvider
{
    internal Subscription Subscription
    {
        get => default;
        set
        {
        }
    }

    internal Subscription Dependency
    {
        get => default;
        set
        {
        }
    }

    public abstract Subscription CreateDomestic();
    public abstract Subscription CreateEducational();
    public abstract Subscription CreatePremium();

    public void PurchaseAll()
    {
        Console.WriteLine($"\n>> Purchasing via {GetType().Name}:");
        CreateDomestic().Describe();
        CreateEducational().Describe();
        CreatePremium().Describe();
    }
}