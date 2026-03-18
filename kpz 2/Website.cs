namespace Lab2_DesignPatterns.Task1_FactoryMethod;

class WebSite : SubscriptionProvider
{
    public override Subscription CreateDomestic()
    {
        var sub = new DomesticSubscription();
        sub.ApplyDiscount(10); // онлайн знижка
        sub.AddFeature("Web Bonus Channel");
        return sub;
    }

    public override Subscription CreateEducational()
    {
        var sub = new EducationalSubscription();
        sub.ApplyDiscount(15); // студентам онлайн дешевше
        return sub;
    }

    public override Subscription CreatePremium()
    {
        var sub = new PremiumSubscription();
        sub.ApplyDiscount(20); // акція на сайті
        sub.AddFeature("Exclusive Web Content");
        return sub;
    }
}