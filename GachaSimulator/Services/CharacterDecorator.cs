//Provides a base for adding enhancements to characters
public abstract class CharacterDecorator : ICharacterEffect
{
    //Stores the original character or decorated character
    protected ICharacterEffect character;

    //Receives the character that will be enhanced
    public CharacterDecorator(ICharacterEffect character)
    {
        this.character = character;
    }

    //Gets the character's name
    public virtual string Name => character.Name;

    //Gets the character's rarity
    public virtual Rarity Rarity => character.Rarity;

    //Gets the character's enhancement level
    public virtual int EnhancementLevel => character.EnhancementLevel;

    //Gets the character's attack power
    public virtual int Attack => character.Attack;

    //Gets the character's defense power
    public virtual int Defense => character.Defense;
}