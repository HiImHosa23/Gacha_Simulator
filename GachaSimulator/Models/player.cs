//Allows me to use lists to store multiple characters
using System.Collections.Generic;

//Represents the player in the game
public class Player
{
    //Stores the player's name
    public string Name {get; set;}
    //Stores how many coins the player currently has
    public int Coins {get; set;}

    //Stores the characters collected by the player
    public List<ICharacterEffect> Collection {get; set;}

    //Stores duplicate characters that can be used for enhancements
    public List<Character> Duplicates {get; set;}
    //Creates a player with a name and starting amount
    public Player(string name, int coins)
    {
        Name = name;
        Coins = coins;
        Collection = new List<ICharacterEffect>();
        Duplicates = new List<Character>();
    }
}