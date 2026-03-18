namespace Lab2_DesignPatterns.Task1_FactoryMethod;

class MobileApp : SubscriptionProvider
{
    public override Subscription CreateDomestic()
    {
        var sub = new DomesticSubscription();
        sub.AddFeature("Mobile Offline Mode");
        return sub;
    }

    public override Subscription CreateEducational()
    {
        var sub = new EducationalSubscription();
        sub.AddFeature("Mobile Notes Feature");
        return sub;
    }

    public override Subscription CreatePremium()
    {
        var sub = new PremiumSubscription();
        sub.ApplyDiscount(5); // маленька знижка
        sub.AddFeature("Mobile Early Access");
        return sub;
    }
}