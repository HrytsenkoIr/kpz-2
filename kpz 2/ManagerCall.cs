namespace Lab2_DesignPatterns.Task1_FactoryMethod;

class ManagerCall : SubscriptionProvider
{
    public override Subscription CreateDomestic()
    {
        var sub = new DomesticSubscription();
        sub.ChangeMinPeriod(6); // менеджер нав'язує довший термін
        return sub;
    }

    public override Subscription CreateEducational()
    {
        var sub = new EducationalSubscription();
        sub.ChangeMinPeriod(12); // контракт
        return sub;
    }

    public override Subscription CreatePremium()
    {
        var sub = new PremiumSubscription();
        sub.ApplyDiscount(30); // може дати велику знижку
        sub.AddFeature("VIP Support");
        return sub;
    }
}