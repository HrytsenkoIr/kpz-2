public class CharacterDirector : Character
{

    public Character CreateHero()
    {
        return new HeroBuilder()
            .SetHeight(120)
            .SetBuild("Fat")
            .SetHairColor("Gray")
            .SetEyeColor("Blue")
            .SetClothes("Ragged robes")
            .AddInventoryItem("Stick")
            .AddDeed("Took away from the rich and gave to himself")
            .AddDeed("Kidnapped the princess in order to save her")
            .Build();
    }

    public Character CreateEnemy()
    {
        return new EnemyBuilder()
            .SetHeight(2000)
            .SetBuild("Muscular")
            .SetHairColor("Black")
            .SetEyeColor("Red")
            .SetClothes("Dark Robes")
            .AddInventoryItem("Dark Staff")
            .AddDeed("Looked so scary that a child cried")
            .AddDeed("Insulted the King")
            .Build();
    }
}