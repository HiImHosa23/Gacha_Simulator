# Gacha_Simulator

**Project Description**

This application lets users play games or simply stay online to earn money, which they can use to get gacha characters.

**Planned Project Structure**

* Models/
* Interfaces/
* Services/
* Program.cs

**1st Design Pattern: Singleton (Creational)**

The first design pattern I have implemented is Singleton. This is used in the GachaManager class.

The pattern makes sure that there is only one GachaManager. This way, the whole program can use the same manager instead of making multiple instances.

The manager handles gacha pulls and keeps track of the total number of pulls.

Why?: 

I chose this because I wanted one central manager to handle the gacha system and keep track of the pulls. If I had multiple managers it would have separate instances to track different information.

**2nd Design Pattern: Strategy (Behavioral)**

The second design pattern I have implemented is Strategy. This is used for the mini-games in my project.

The pattern allows the player to choose between different mini-games without changing the main program.

The IEarningStrategy interface is used by the CoinFlipGame and NumberGuessingGame classes. Each game has its own rules for earning coins.

Why?:

I chose Strategy because I wanted players to have different ways to earn coins without putting all the mini-game logic into a singular place. It also makes it easier to add more mini-games in the future.

**3rd Design Pattern: Decorator (Structural)**

The third design pattern I have implemented is Decorator. This is used to enhance characters in my project.

Players will be able to use duplicate characters that they own to add bonuses to their original characters. These bonuses can increase stats like attack and defense.

The CharacterDecorator class provides the base for adding enhancements. The AttackBonus and DefenseBonus classes add their own bonuses.

The Decorator pattern allows adding enhancements without changing the original Character class.

Why?: 

I chose Decorator because I wanted players to be able to enchance their characters without constantly changing the original Character class. Then if you want to add more types of bonuses in the future it'll be easy.

**Current Progress**

* Create GachaManager class
* Add private constructor to prevent other classes from creating new instances
* Add a static instance and a GetInstance() method
* Create a basic gacha pull method
* Add a counter to keep track of total pulls
* Add different character rarities: Common, Rare, Epic, Legendary, Mythic
* Create Player class to store player's coins and character collection
* Create currency system to track the player's balance
* Gacha pulls cost 100 coins
* Prevent players from pulling with insufficient funds.
* Create IEarningStrategy interface
* Implement CoinFlipGame and NumberGuessingGame
* Allow players to choose between different mini-games
* Implement ICharacterEffect interface
* Create the CharacterDecorator, Attack Bonus, and DefenseBonus classes.
* Allow players to collect duplicate characters.
* Allow players to use duplicates to enhance existing characters.
* Test that multiple variables access the same manager instance
* Test successful pulls and insufficient funds
* Test that both mini-games work using the Strategy Pattern
* Test that character enhancements work using the Decorator Pattern.

**Future Implementation Plans**

* Add a way to trade duplicates for coins
* Add more mini-games
* Add more character enhancements
* Make collection permanent
* Have a way to let player know they have collected all characters
* Add more characters maybe even weapons
* Fighting game to use characters
* Idle money earning??
* Make this have a proper GUI and not console
