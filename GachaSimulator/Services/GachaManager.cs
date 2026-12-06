using System;
// Handles the gacha system and uses the Singleton design pattern
public class GachaManager
{
    //Stores the one instance of GachaManager
    private static GachaManager instance = new GachaManager();
    //Generates random numbers and selects random characters
    private Random random = new Random();
    //Handles the player's coins and pull costs
    private CurrencyService currencyService = new CurrencyService();


    // Private constructor prevents other classes from creating new GachaManager instances
    private GachaManager()
    {
    }

    // Provides access to the one shared GachaManager instance
    public static GachaManager GetInstance()
    {
        return instance;
    }

    // Tracks the total number of successful gacha pulls
    public int TotalPulls {get; private set;}

    // Handles the process of performing a gacha pull
    public void PerformPull(Player player)
    {
        //Checks if the player can afford a pull
        if(!currencyService.SpendCoins(player))
        {
            // Displays a message if the player cannot afford a pull
            Console.WriteLine("Not enough coins for a pull!");
            return;
        }

        //Increases the pull count after a successful payment
        TotalPulls++;

        //Generates a random number between 1 and 100
        int roll = random.Next(1, 101);

        //Stores the rarity that will be assigned to the character
        Rarity rarity;

        //Determinea the character's rarity
        if(roll <= 60)
            rarity = Rarity.Common;
        else if (roll <= 85)
            rarity = Rarity.Rare;
        else if (roll <= 95)
            rarity = Rarity.Epic;
        else if (roll <= 99)
            rarity = Rarity.Legendary;
        else 
            rarity = Rarity.Mythic;

        //Character names for each rarity
        string[] names;

        //Selects a group of character names based on their rarity
        switch (rarity)
        {
            case Rarity.Common:
                names = new string[] {"Alice", "Amber", "Lily"};
                break;
            case Rarity.Rare:
                names = new string[] {"Luna", "Missy", "Alex"};
                break;
            case Rarity.Epic:
                names = new string[] {"Yuki", "Luke", "Seungil"};
                break;
            case Rarity.Legendary:
                names = new string[] {"Archer", "Stella", "Elias"};
                break;
            case Rarity.Mythic:
                names = new string[] {"Celeste", "Seraphina", "Vincent"};
                break;
            // Provides a default group of names if no other case matches
            default:
                names = new string[] { "Celeste", "Seraphina", "Vincent" };
                break;
        }

        //Select a random character name
        string name = names[random.Next(names.Length)];

        //Create the character and add it to the player's collection
        Character character = new Character(name, rarity);
        player.Collection.Add(character);

        //Displays the character the player received
        Console.WriteLine($"You got {character.Name} - {character.Rarity}!");
        
    }
}