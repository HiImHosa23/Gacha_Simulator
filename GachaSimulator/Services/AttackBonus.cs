//Adds an attack bonus to a character
public class AttackBonus : CharacterDecorator
{
    //Receives the character that will receive the attack bonus
    public AttackBonus(ICharacterEffect character) : base(character)
    {
    }

    //Increases the character's attack by 10
    public override int Attack => character.Attack + 10;

    //Increases the enhancement level by one
    public override int EnhancementLevel => character.EnhancementLevel + 1;
}