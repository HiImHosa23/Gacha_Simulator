public class CurrencyService
{
    //Cost of one pull
    public int PullCost {get; private set;} = 100;

    //Checks if the player has enough coins
    public bool CanAffordPull(Player player)
    {
        return player.Coins >= PullCost;
    }

    //Takes a coins from the player
    public bool SpendCoins(Player player)
    {
        if(!CanAffordPull(player))
        {
            return false;
        }

        player.Coins -= PullCost;
        return true;
    }

    //Gives coins to the player
    public void AddCoins(Player player, int amount)
    {
        if(amount > 0)
        {
            player.Coins += amount;
        }
    }
}