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
manager.PerformPull(player);

//Displays the player's collection
Console.WriteLine("\n--- Your Collection ---");

foreach(Character character in player.Collection)
{
    Console.WriteLine($"{character.Name} - {character.Rarity}");
}

//Displays remaining coins and total pulls
Console.WriteLine($"\nRemaining coins: {player.Coins}");
Console.WriteLine($"\nTotal pulls: {manager.TotalPulls}");

//Singleton Example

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
//same manager. 