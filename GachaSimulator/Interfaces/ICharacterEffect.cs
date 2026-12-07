//Defines the shared rules for characters and their enhancements
public interface ICharacterEffect //Show in demo
{
    //Gets the character's name
    string Name {get;}
    //Gets the character's rarity
    Rarity Rarity {get;}
    //Gets the character's current enhancement level
    int EnhancementLevel { get; }
    //Gets the character's attack power
    int Attack {get;}
    //Gets the character's defense power
    int Defense {get;}
}