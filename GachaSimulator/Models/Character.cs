//Defines the different rarity levels a character can have
public enum Rarity
{
    Common,
    Rare,
    Epic,
    Legendary,
    Mythic
}

//Represents a character that the player can collect
public class Character
{
    //Stores the character's name
    public string Name {get; set;}
    //Stores the character's rarity
    public Rarity Rarity {get; set;}

    //Creates the character with the two variables
    public Character(string name, Rarity rarity)
    {
        Name = name;
        Rarity = rarity;
    }
}