//Defines the rules that all coin-earning strategies must follow
public interface IEarningStrategy //Show in demo
{
    //Each strategy must provide its own way of playing and earning coins
    void Play(Player player);
}