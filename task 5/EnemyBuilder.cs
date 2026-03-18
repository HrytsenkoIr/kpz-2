public class EnemyBuilder : Character, ICharacterBuilder
{
    private Character _character = new Character();

    public ICharacterBuilder SetHeight(int height) { _character.Height = height; return this; }
    public ICharacterBuilder SetBuild(string build) { _character.Build = build; return this; }
    public ICharacterBuilder SetHairColor(string color) { _character.HairColor = color; return this; }
    public ICharacterBuilder SetEyeColor(string color) { _character.EyeColor = color; return this; }
    public ICharacterBuilder SetClothes(string clothes) { _character.Clothes = clothes; return this; }
    public ICharacterBuilder AddInventoryItem(string item) { _character.Inventory.Add(item); return this; }

    public ICharacterBuilder AddDeed(string deed)
    {
        _character.EvilDeeds.Add(deed);
        return this;
    }

    public Character Build()
    {
        return _character;
    }
}