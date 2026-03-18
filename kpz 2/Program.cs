using Lab2_DesignPatterns.Task1_FactoryMethod;

List<SubscriptionProvider> providers = new()
{
    new WebSite(),
    new MobileApp(),
    new ManagerCall()
};

foreach (var provider in providers)
    provider.PurchaseAll();