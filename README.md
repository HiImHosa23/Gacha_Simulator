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
* Test that multiple variables access the same manager instance

**Future Implementation Plans**

* Create a coin/token/money system to track the user's balance.
* Add mini-games such as coin flips or memory games.
* Implement a gacha system that randomly generates collectible characters
* Introduce different chracter rarity levels, like Common, Rare, Epic, Legendary, Mythic, etc.
* Allow users to collect duplicate characters (extra: maybe trade in for more coins/tokens/money).
