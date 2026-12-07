using System;

//NumberGuessinggGame is another way to earn coins
public class NumberGuessingGame : IEarningStrategy //Show in demo
{
    //Generates the random number the player needs to guess
    private Random random = new Random();

    //Starts the number guessing game
    public void Play(Player player)
    {
        Console.WriteLine("\n--- Number Guessing Game ---");
        Console.WriteLine("Guess a number between 1 and 5: ");

        //Read the player's guess
        string input = Console.ReadLine();
        int guess;

        //Keep asking until the player enters a valid number
        while(!int.TryParse(input, out guess) || guess < 1 || guess > 5)
        {
            Console.Write("Please enter a whole number from 1 to 5: ");
            input = Console.ReadLine();
        }
        
        //Generate a random number between 1 and 5
        int answer = random.Next(1, 6);

        //Show the correct number
        Console.WriteLine($"The number was: {answer}");

        //Check if the player's guess was correct
        if(guess == answer)
        {
            //Give the player 100 coins for guessing correctly
            player.Coins += 100;

            Console.WriteLine("Correct! You earned 100 coins!");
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