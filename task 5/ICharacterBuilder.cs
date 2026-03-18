public interface ICharacterBuilder
{
    ICharacterBuilder SetHeight(int height);
    ICharacterBuilder SetBuild(string build);
    ICharacterBuilder SetHairColor(string color);
    ICharacterBuilder SetEyeColor(string color);
    ICharacterBuilder SetClothes(string clothes);
    ICharacterBuilder AddInventoryItem(string item);
    ICharacterBuilder AddDeed(string deed);
    Character Build();
}