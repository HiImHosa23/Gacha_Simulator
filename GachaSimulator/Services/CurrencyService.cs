public class CurrencyService
{
    public int PullCost {get; private set;} = 100;

    public bool CanAffordPull(Player player)
    {
        return player.Coins >= PullCost;
    }

    public bool SpendCoins(Player player)
    {
        if(!CanAffordPull(player))
        {
            return false;
        }

        player.Coins -= PullCost;
        return true;
    }

    public void AddCoins(Player player, int amount)
    {
        if(amount > 0)
        {
            player.Coins += amount;
        }
    }
}