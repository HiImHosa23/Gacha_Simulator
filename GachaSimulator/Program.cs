Player player = new Player("Player", 500); //just some random starter coins

GachaManager manager = GachaManager.GetInstance();

Console.WriteLine($"Starting coins: {player.Coins}\n");

for(int i = 0; i < 5; i++)
{
    manager.PerformPull(player);
}

manager.PerformPull(player);

Console.WriteLine("\n--- Your Collection ---");

foreach(Character character in player.Collection)
{
    Console.WriteLine($"{character.Name} - {character.Rarity}");
}

Console.WriteLine($"\nRemaining coins: {player.Coins}");
Console.WriteLine($"\nTotal pulls: {manager.TotalPulls}");