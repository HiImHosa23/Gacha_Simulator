public enum Rarity
{
    Common,
    Rare,
    Epic,
    Legendary,
    Mythic
}

public class Character
{
    public string Name {get; set;}
    public Rarity Rarity {get; set;}

    public Character(string name, Rarity rarity)
    {
        Name = name;
        Rarity = rarity;
    }
}