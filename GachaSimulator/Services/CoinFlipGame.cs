using System;

//Handles the coin-flip mini-game
public class CoinFlipGame : IEarningStrategy //Show in demo
{
    //Generate a random coin flip
    private Random random = new Random();

    //Starts the game and handles the player's guess
    public void Play(Player player)
    {
        //Ask player to choose Heads or Tails
        Console.WriteLine("\n--- Coin Flip Game ---");
        Console.WriteLine("Choose Heads or Tails: ");

        //Read the player's guess
        string guess = Console.ReadLine();

        //Keep asking until the player enters a valid choice
        while (!guess.Equals("Heads", StringComparison.OrdinalIgnoreCase) &&
                !guess.Equals("Tails", StringComparison.OrdinalIgnoreCase))
        {
            Console.Write("Please enter Heads or Tails: ");
            guess = Console.ReadLine();
        }
        
        //Generate a random number: 0 or 1
        int flip = random.Next(0, 2);

        //Convert the random number into a coin result
        string result;

        if (flip == 0)
            result = "Heads";
        else
            result = "Tails";

        //Display the coin flip result
        Console.WriteLine($"The coin landed on: {result}");

        //Check if the player's guess matches the result
        if(guess.Equals(result, StringComparison.OrdinalIgnoreCase))
        {
            //Give the player 100 coins for guessing correctly
            player.Coins += 100;

            Console.WriteLine("Correct guess! You earned 100 coins");
        }
        else
        {
            //The player receives no coins for an incorrect guess
            Console.WriteLine("Wrong guess! Better luck next time!");
        }

        //Display the player's updated coin balance
        Console.WriteLine($"Your coins: {player.Coins}");
    }
}