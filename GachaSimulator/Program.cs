//Just some random starter coins for the player
Player player = new Player("Player", 500); 

//Get the GachaManager Singleton instance
GachaManager manager = GachaManager.GetInstance();

//Displays the starting coins
Console.WriteLine($"Starting coins: {player.Coins}\n");

//Perform 5 gacha pulls
for(int i = 0; i < 5; i++)
{
    manager.PerformPull(player);
}

//Extra pull with no coins left
// manager.PerformPull(player);

//Displays the player's collection
Console.WriteLine("\n--- Your Collection ---");

foreach(Character character in player.Collection)
{
    Console.WriteLine($"{character.Name} - {character.Rarity}");
}

//Displays remaining coins and total pulls
Console.WriteLine($"\nRemaining coins: {player.Coins}");
Console.WriteLine($"\nTotal pulls: {manager.TotalPulls}");

//Display the available mini-games
Console.WriteLine("\n--- Earn Coins ---");
Console.WriteLine("1. Coin Flip");
Console.WriteLine("2. Number Guessing");
Console.WriteLine("Choose a game: ");

string choice = Console.ReadLine();

//Store the selected game as an earning strategy
IEarningStrategy earningGame;

//Choose which strategy to use
if(choice == "1")
{
    earningGame = new CoinFlipGame();
}
else if(choice == "2")
{
    earningGame = new NumberGuessingGame();
}
else 
{
    Console.WriteLine("Invalid choice. No game selected.");
    earningGame = null;
}

//Start the selected game
if(earningGame != null)
{
    earningGame.Play(player);
}

//The Singleton Design Pattern

//Gets the Singleton instance twice
GachaManager manager1 = GachaManager.GetInstance();
GachaManager manager2 = GachaManager.GetInstance();

//Checks if both variables reference the same instance
Console.WriteLine("\n--- Singleton Test ---");
Console.WriteLine($"Same instance: {manager1 == manager2}");
//Performs a pull using the first manager
Console.WriteLine("\nTesting shared pull count:");

manager1.PerformPull(player);

//Both managers should show the same total pull count
//because they reference the same GachaManager instance
Console.WriteLine($"Manager 1 pulls: {manager1.TotalPulls}");
Console.WriteLine($"Manager 2 pulls: {manager2.TotalPulls}");

//What? (In a way I can understand)
//Create two variables man1 and man2... they get the GachaManager using GetInstance then check if they were the same
//instance which turns out to be true. Then we use manager1 to perform a pull and check the pull
//count through both variables. They showed the same number which proves that they are using the
//same manager. In the actual program I use one shared manager that handles the gacha system.

//The Strategy Design Pattern

// Create a strategy variable using the interface
IEarningStrategy earningStrategy;

// Assign the Coin Flip game to the strategy
earningStrategy = new CoinFlipGame();

Console.WriteLine("\n--- Strategy Pattern Test ---");
Console.WriteLine("Testing Coin Flip strategy:");

earningStrategy.Play(player);

// Switch to the Number Guessing game
earningStrategy = new NumberGuessingGame();

Console.WriteLine("\nTesting Number Guessing strategy:");

earningStrategy.Play(player);

//What?
//Create a variable that can hold different earning games using IEarningStrategy. 
//First, assign CoinFlipGame to it and play then assign NumberGuessingGame to the same
//variable and play that. Both games use the same Play() method, even though they 
//have different rules. This shows that we can switch between two strategies while using the same
//method. In the actual program the player chooses which game they want to play. 