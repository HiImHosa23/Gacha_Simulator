using System.Collections.Generic;

public class Player
{
    public string Name {get; set;}
    public int Coins {get; set;}

    public List<Character> Collection {get; set;}
    public Player(string name, int coins)
    {
        Name = name;
        Coins = coins;
        Collection = new List<Character>();
    }
}