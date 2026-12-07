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
public class Character : ICharacterEffect
{
    //Stores the character's name
    public string Name {get; set;}
    //Stores the character's rarity
    public Rarity Rarity {get; set;}
    //Stores the character's attack power
    public int Attack {get; set;}
    //Stores the character's defense power
    public int Defense {get; set;}
    // Stores how many times the character has been enhanced
    public int EnhancementLevel { get; set; }

    //Creates the character with the two variables
    public Character(string name, Rarity rarity)
    {
        Name = name;
        Rarity = rarity;
        Attack = 10;
        Defense = 10;
        EnhancementLevel = 0;
    }
}