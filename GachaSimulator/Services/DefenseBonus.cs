//Adds a defense bonus to a character
public class DefenseBonus : CharacterDecorator
{
    //Receives the character that will receive the defense bonus
    public DefenseBonus(ICharacterEffect character) : base(character)
    {
    }

    //Increases the character's defense by 10
    public override int Defense => character.Defense + 10;
}