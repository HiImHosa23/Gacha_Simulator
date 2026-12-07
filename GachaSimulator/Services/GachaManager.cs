using System;
using System.Linq;
// Handles the gacha system and uses the Singleton design pattern
public class GachaManager
{
    //Stores the one instance of GachaManager
    private static GachaManager instance = new GachaManager(); //Show in demo
    //Generates random numbers and selects random characters
    private Random random = new Random();
    //Handles the player's coins and pull costs
    private CurrencyService currencyService = new CurrencyService();


    // Private constructor prevents other classes from creating new GachaManager instances
    private GachaManager() //Show in demo
    {
    }

    // Provides access to the one shared GachaManager instance
    public static GachaManager GetInstance() //Show in demo
    {
        return instance;
    }

    // Tracks the total number of successful gacha pulls
    public int TotalPulls { get; private set; }

    // Handles the process of performing a gacha pull
    public void PerformPull(Player player)
    {
        //Checks if the player can afford a pull
        if (!currencyService.SpendCoins(player))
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
        if (roll <= 60)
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
                names = new string[] { "Alice", "Amber", "Lily" };
                break;
            case Rarity.Rare:
                names = new string[] { "Luna", "Missy", "Alex" };
                break;
            case Rarity.Epic:
                names = new string[] { "Yuki", "Luke", "Seungil" };
                break;
            case Rarity.Legendary:
                names = new string[] { "Archer", "Stella", "Elias" };
                break;
            case Rarity.Mythic:
                names = new string[] { "Celeste", "Seraphina", "Vincent" };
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

        //Check if the player already owns this character
        bool alreadyOwned = player.Collection.Any(
            existing => existing.Name == character.Name
        );

        //Store duplicates separately
        if (alreadyOwned)
        {
            player.Duplicates.Add(character);
            Console.WriteLine($"You got a duplicate: {character.Name} - {character.Rarity}!");
        }
        else
        {
            player.Collection.Add(character);
            Console.WriteLine($"You obtained {character.Name} - {character.Rarity}!");
        }
    }

    // Uses a duplicate character to enhance an owned character
    public void EnhanceCharacter(Player player, string characterName)
    {
        // Find the duplicate that matches the selected character
        Character duplicate = player.Duplicates.FirstOrDefault(
            character => character.Name == characterName
        );

        // Check if a duplicate exists
        if (duplicate == null)
        {
            Console.WriteLine("No duplicate available for this character!");
            return;
        }

        // Find the original character in the collection
        ICharacterEffect original = player.Collection.FirstOrDefault(
            character => character.Name == characterName
        );

        // Check if the original character exists
        if (original == null)
        {
            Console.WriteLine("Character not found in your collection!");
            return;
        }

        // Apply an attack and defense bonus
        ICharacterEffect enhanced = new AttackBonus(original); //Show in demo
        enhanced = new DefenseBonus(enhanced);

        // Replace the original character with the enhanced version
        int characterIndex = player.Collection.IndexOf(original);
        player.Collection[characterIndex] = enhanced;

        // Remove the duplicate after using it
        player.Duplicates.Remove(duplicate);

        Console.WriteLine($"{characterName} has been enhanced to Level {enhanced.EnhancementLevel}!");
    }
}