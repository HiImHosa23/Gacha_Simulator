public class GachaManager
{
    private static GachaManager instance = new GachaManager();

    private GachaManager()
    {
    }

    public static GachaManager GetInstance()
    {
        return instance;
    }

    public int TotalPulls {get; private set;}

    public void PerformPull()
    {
        TotalPulls++;
        Console.WriteLine("You performed a gacha pull!");
    }
}