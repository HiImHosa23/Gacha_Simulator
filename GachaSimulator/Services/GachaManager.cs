using System;
public class GachaManager
{
    private static GachaManager instance = new GachaManager();
    private Random random = new Random();
    private CurrencyService currencyService = new CurrencyService();


    private GachaManager()
    {
    }

    public static GachaManager GetInstance()
    {
        return instance;
    }

    public int TotalPulls {get; private set;}

    public void PerformPull(Player player)
    {
        if(!currencyService.SpendCoins(player))
        {
            Console.WriteLine("Not enough coins for a pull!");
            return;
        }

        TotalPulls++;

        int roll = random.Next(1, 101);

        Rarity rarity;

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

        string[] names;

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
            default:
                names = new string[] { "Celeste", "Seraphina", "Vincent" };
                break;
        }

        string name = names[random.Next(names.Length)];

        Character character = new Character(name, rarity);
        player.Collection.Add(character);

        Console.WriteLine($"You got {character.Name} - {character.Rarity}!");
        
    }
}