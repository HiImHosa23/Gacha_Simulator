# Gacha_Simulator

**Project Description**

This website lets users play games or simply stay online to earn money, which they can use to get gacha characters.

**Planned Project Structure**

* Models/
* Interfaces/
* Services/
* Program.cs

**1st Design Pattern: Singleton**

The first design pattern I have implemented is Singleton. This is used in the GachaManager class.

The pattern makes sure that there is only one GachaManager. This way, the whole program can use the same manager instead of making multiple instances.

The manager handles gacha pulls and keeps track of the total number of pulls.

**Current Progress**

* Create GachaManger class
* Add private constructor to prevent other classes from creating new instances
* Add a static instance and a GetInstance() method
* Create a basic gacha pull method
* Add a counter to keep track of total pulls
* Add different character rarities: Common, Rare, Epic, Lengendary, Mythic
* Create Player class to store player's coins and character collection
* Create currency system to track the player's balance
* Gacha pulls cost 100 coins
* Prevent players from pulling with insufficient funds.
* Test that multiple variables access the same manager instance
* Test successful pulls and insufficient funds

**Future Implementation Plans**

* Add mini-games such as coin flips or memory games.
* Allow players to collect duplicate characters
* Add a way to trade duplicates for coins
