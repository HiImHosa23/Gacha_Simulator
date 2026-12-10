using System;
using System.Linq;

// Controls the main game and its features
public class Program
{
    // Starts the game
    public static void Main(string[] args)
    {
        // Create a player with 500 starting coins
        Player player = new Player("Player", 500);

        // Get the shared GachaManager instance
        GachaManager manager = GachaManager.GetInstance();

        Console.WriteLine("Starting coins: " + player.Coins);

        // Perform five gacha pulls
        Console.WriteLine("\n--- Gacha Pulls ---");

        for (int i = 0; i < 5; i++)
        {
            manager.PerformPull(player);
        }

        // Display the player's collection
        DisplayCollection(player);

        // Display the player's remaining coins and total pulls
        Console.WriteLine($"\nRemaining coins: {player.Coins}");
        Console.WriteLine($"Total pulls: {manager.TotalPulls}");

        // Let the player choose a mini-game
        PlayMiniGame(player);

        // Let the player use duplicates to enhance characters
        EnhanceCharacter(player, manager);

        // Display the collection again to show updated stats
        DisplayCollection(player);

        Console.WriteLine("\nThanks for playing!");


        //Demos
        //TestSingleton();
        //TestStrategy(player);
        //TestDecorator();
    }

    // Displays the player's character collection
    public static void DisplayCollection(Player player)
    {
        Console.WriteLine("\n--- Your Collection ---");

        foreach (ICharacterEffect character in player.Collection)
        {
            Console.WriteLine(
                $"{character.Name} - {character.Rarity} " +
                $"(Enhancement Level: {character.EnhancementLevel})"
            );
        }
    }

    // Lets the player choose a mini-game
    public static void PlayMiniGame(Player player)
    {
        Console.WriteLine("\n--- Earn Coins ---");
        Console.WriteLine("1. Coin Flip");
        Console.WriteLine("2. Number Guessing");
        Console.Write("Choose a game: ");

        string choice = Console.ReadLine();

        // Store the selected game as an earning strategy
        IEarningStrategy earningGame; //Show in demo

        if (choice == "1")
        {
            earningGame = new CoinFlipGame();
        }
        else if (choice == "2")
        {
            earningGame = new NumberGuessingGame();
        }
        else
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        // Start the selected mini-game
        earningGame.Play(player); //Show in demo
    }

    // Allows the player to enhance a character using a duplicate
    public static void EnhanceCharacter(Player player, GachaManager manager)
    {
        // Get the names of characters with available duplicates
        var availableCharacters = player.Duplicates
            .Select(duplicate => duplicate.Name)
            .Distinct()
            .ToList();

        Console.WriteLine("\n--- Character Enhancement ---");

        // Check if duplicates are available
        if (availableCharacters.Count == 0)
        {
            Console.WriteLine("You don't have any duplicates to use.");
            return;
        }

        // Display characters that can be enhanced
        Console.WriteLine("Choose a character to enhance:");

        for (int i = 0; i < availableCharacters.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {availableCharacters[i]}");
        }

        Console.Write("Enter your choice: ");
        string choice = Console.ReadLine();

        // Check if the player's choice is valid
        if (!int.TryParse(choice, out int selectedChoice) ||
            selectedChoice < 1 ||
            selectedChoice > availableCharacters.Count)
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        // Get the selected character's name
        string characterName = availableCharacters[selectedChoice - 1];

        // Find the original character
        ICharacterEffect character = player.Collection.FirstOrDefault(
            existing => existing.Name == characterName
        );

        if (character == null)
        {
            Console.WriteLine("Character not found.");
            return;
        }

        // Display the character's original stats
        Console.WriteLine($"\nEnhancing {characterName}...");
        Console.WriteLine($"Original Attack: {character.Attack}");
        Console.WriteLine($"Original Defense: {character.Defense}");

        // Use the duplicate to enhance the character
        manager.EnhanceCharacter(player, characterName);

        // Find the enhanced character
        character = player.Collection.FirstOrDefault(
            existing => existing.Name == characterName
        );

        // Display the updated stats
        Console.WriteLine("\n--- Enhancement Results ---");
        Console.WriteLine($"Attack: {character.Attack}");
        Console.WriteLine($"Defense: {character.Defense}");
        Console.WriteLine($"Enhancement Level: {character.EnhancementLevel}");
        Console.WriteLine($"Remaining duplicates: {player.Duplicates.Count}");
    }


    // DESIGN PATTERN DEMOS

    // Demonstrates the Singleton pattern
    public static void TestSingleton()
    {
        GachaManager manager1 = GachaManager.GetInstance();
        GachaManager manager2 = GachaManager.GetInstance();

        Console.WriteLine("\n--- Singleton Test ---");
        Console.WriteLine($"Same instance: {manager1 == manager2}");
        Console.WriteLine($"Manager 1 pulls: {manager1.TotalPulls}");
        Console.WriteLine($"Manager 2 pulls: {manager2.TotalPulls}");
    }

    //What? (In a way I can understand)
    //Create two variables man1 and man2... they get the GachaManager using GetInstance then check if they were the same
    //instance which turns out to be true. Then we use manager1 to perform a pull and check the pull
    //count through both variables. They showed the same number which proves that they are using the
    //same manager. In the actual program I use one shared manager that handles the gacha system. 
    //This all means that I don't have to create a new manager every time I need to perform a gacha
    //pull.

    // Demonstrates the Strategy pattern
    public static void TestStrategy(Player player)
    {
        Console.WriteLine("\n--- Strategy Pattern Test ---");

        IEarningStrategy earningStrategy = new CoinFlipGame();

        Console.WriteLine("Testing Coin Flip:");
        earningStrategy.Play(player);

        earningStrategy = new NumberGuessingGame();

        Console.WriteLine("\nTesting Number Guessing:");
        earningStrategy.Play(player);
    }

    //What?
    //Create a variable that can hold different earning games using IEarningStrategy. 
    //First, assign CoinFlipGame to it and play then assign NumberGuessingGame to the same
    //variable and play that. Both games implement the same interface, even though they 
    //have different rules of earning coins. 
    //In the actual program the player chooses which game they want to play. If you want to add
    //another game later you can create another class using the IEarningStrategy without having 
    //to completely rewrite the existing mini-games

    // Demonstrates the Decorator pattern
    public static void TestDecorator()
    {
        Console.WriteLine("\n--- Decorator Pattern Test ---");

        // Create a character with starting stats
        Character testCharacter = new Character("Stella", Rarity.Legendary);

        Console.WriteLine($"Original Attack: {testCharacter.Attack}");
        Console.WriteLine($"Original Defense: {testCharacter.Defense}");

        // Add an attack and defense bonus
        ICharacterEffect enhancedCharacter = new AttackBonus(testCharacter);
        enhancedCharacter = new DefenseBonus(enhancedCharacter);

        Console.WriteLine($"Enhanced Attack: {enhancedCharacter.Attack}");
        Console.WriteLine($"Enhanced Defense: {enhancedCharacter.Defense}");
        Console.WriteLine($"Enhancement Level: {enhancedCharacter.EnhancementLevel}");
    }

    //What?
    //This pattern allows me to add bonuses to a character by wrapping it with different decorators.
    //Create a character with the temporary name Stella and she has the starting attack and defense
    //stats. Then we use AttackBonus and DefenseBonus to increase both stats by 10. Then we display
    //the original and enhanced stats to see the difference. This shows that the pattern allows 
    //adding new bonuses to character without changing the original character class. In the actual
    //program players use duplicate characters to use these enhancements. You can add more bonuses later 
    //like health or speed, without putting all the enchancement rules directly in the Character class
}
