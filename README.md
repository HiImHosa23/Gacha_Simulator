# Gacha_Simulator

**Project Description**

This application lets users play games or simply stay online to earn money, which they can use to get gacha characters.

**Planned Project Structure**

* Models/
* Interfaces/
* Services/
* Program.cs

**1st Design Pattern: Singleton**

The first design pattern I have implemented is Singleton. This is used in the GachaManager class.

The pattern makes sure that there is only one GachaManager. This way, the whole program can use the same manager instead of making multiple instances.

The manager handles gacha pulls and keeps track of the total number of pulls.

**2nd Design Pattern: Strategy**

The second design pattern I have implemented is Strategy. This is used for the mini-games in my project.

The pattern allows the player to choose between different mini-games without changing the main program.

The IEarningStrategy interface is used by the CoinFlipGame and NumberGuessingGame classes. Each game has its own rules for earning coins.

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
* Test that multiple variables access the same manager instance
* Test successful pulls and insufficient funds
* Test that both mini-games work using the Strategy Pattern

**Future Implementation Plans**

* Allow players to collect duplicate characters
* Add a way to trade duplicates for coins
* Implement the Decorator design pattern
