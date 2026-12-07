# Oathbound: first prototype

The first playable prototype of **Oathbound**, a roguelike autobattler I'm now developing commercially (coming soon on Steam). Built in Unity 2022.3 with C#.

![Oathbound prototype gameplay](docs/demo.gif)

**Play it in your browser:** [lukamaker.github.io](https://lukamaker.github.io/#play-oathbound-proto)

## The game

Travel across a branching map, recruit units in shops, equip them with items from your backpack, then watch them fight. Units attack on their own and cast a special ability when their mana bar fills.

## How it's built

- **Units are assembled from components, not subclasses.** Each unit's attack and special are `AttackMethod` components (`RapidShot`, `HealAlly`, `SummonUnits`, `JumpSlam`, `KnightShield` and more), and who they target is a separate `TargetMethod` (`ClosestEnemy`, `LowestAlly`). A new unit type is a new combination of these, with no new unit class.
- **`Unit`** owns combat state: stats, health, shields, armour, mana gain and damage taken.
- **Map, shop and inventory** are handled by `MapControl`, `HireUnit`, `BackpackController` and `ItemHolder`.
- `GDD.docx` is the original game design document.

About 2,900 lines of C#, written by hand before I started using AI tools.

## Controls

| Input | Action |
| --- | --- |
| Left-click drag | Move units on the board |
| Click an item, then a unit | Equip the item |
| Click a unit in the shop | Buy it |
| Right-click | Show what a unit or item does |

To play: click the cart icon at the bottom left of the map to open the shop, buy units, return to the map, then click the first skull to fight.

## Third-party assets

Paid Unity Asset Store packs (Synty POLYGON, Kevin Iglesias characters, Simple Nature Pack, Quick Outline, Low Poly Dynamic Skeleton), the character models, Mixamo animations and licensed music are **not included**, because their licences don't allow redistribution. All the code is here, but scenes will show missing models and animations if you open the project.
