# Grotto with Amir

CENG462 Project

## Team

**Amirhossein Saebi**, 24050141029

I worked alone. I built all four levels and both cards.

## About

A 2D platformer with four levels. Shoot arrows, avoid spikes, fight Gloops, collect coins and reach the exit door.

## Cards (both in Level 4)

- **Spike Switch:** Touching a button turns off its spikes for 4 seconds. The button flickers for the last second as a warning, then a coroutine turns the spikes back on. Touching it again restarts the timer.
- **Upward:** The level climbs. The start is at the bottom and the exit door is at the top, three rooms higher.

## Extra

**GloopMaster** is a tougher enemy that takes 15 hits. When it dies, it splits into smaller Gloops: two in Level 3 and three in Level 4.

## How the cave remembers

One GameSession object survives every level change and stores the player's lives and coins.

- The player starts with 3 lives.
- Coins are banked at the exit door. 3 banked coins buy one extra life.
- Dying costs one life and the coins collected in the current level. Banked coins are safe.
- Losing the last life restarts the game from Level 1 with everything reset.

## Controls

| Action | Keys |
|---|---|
| Move and climb ladders | WASD or arrow keys |
| Jump (hold for a higher jump) | Space or Ctrl |
| Shoot | Shift, M or left mouse button |
| Buy a life for 3 banked coins | H |

## Known bugs

- The coin counter includes coins that are not banked yet, so H may do nothing even when it shows 3 or more. It will be fixed by adding a +{_levelCoins} and keep them seperated from _bankedCoins