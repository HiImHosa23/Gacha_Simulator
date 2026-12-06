Player player = new Player("Player", 500); //just some random starter coins

GachaManager manager = GachaManager.GetInstance();

for(int i = 0; i < 5; i++)
{
    manager.PerformPull(player);
}

Console.WriteLine("\n--- Your Collection ---");

foreach(Character character in player.Collection)
{
    Console.WriteLine($"{character.Name} - {character.Rarity}");
}

Console.WriteLine($"\nTotal pulls: {manager.TotalPulls}");