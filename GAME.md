# Collector: Game Description

## Overview
- **Working title:** Collector
- **Genre:** 2D top-down arcade collector
- **Format:** a single screen, short sessions, play until you lose
- **Platform:** WebGL (browser). It also runs in the Unity Editor.

## Core loop
Move → collect items → avoid obstacles → score goes up → the game gets harder → Game Over → restart.

## Controls
| Action | Input |
|---|---|
| Move (8 directions) | WASD / arrow keys (gamepad left stick also works) |
| Menu buttons | Mouse click, or keyboard navigation + Enter |

All input goes through the new Input System. Movement uses the `Player/Move` action from `Assets/InputSystem_Actions.inputactions`.

## Arena
- One screen: the visible area of the orthographic camera.
- Invisible walls on all four edges. The player and the obstacles cannot leave the screen.

## Player
- Moves in 8 directions at a constant speed. There is no gravity and no jumping.
- Cannot leave the arena.
- Touching an item collects it. Touching an obstacle ends the game.

## Items
- A small number of items (1–3) are on the field at the same time.
- Each one appears at a random free position: not inside an obstacle, and not too close to the player.
- Collecting an item gives **+1 score**, and a new item spawns right away.

## Obstacles
- A new obstacle spawns every few seconds, at a random position a safe distance away from the player.
- Each obstacle moves in a random direction at a constant speed and bounces off the arena walls.
- **Difficulty grows over time:** the spawn interval gets shorter and obstacle speed gets higher, up to a fixed cap.
- **Touching an obstacle ends the game.**

## Score and UI
- **Main Menu:** title and a **Play** button.
- **HUD:** current score, shown during play.
- **Game Over:** final score, plus **Restart** and **Menu** buttons.

## Game states
```
Menu ──Play──▶ Playing ──hit obstacle──▶ GameOver
  ▲                ▲                        │
  │                └────────Restart─────────┤
  └──────────────────────Menu───────────────┘
```
Restart resets the game in place. It does not reload the scene and does not restart Unity.

## Art (placeholder)
Simple colored sprites (built-in UI sprite or circles):
- Player: blue
- Items: yellow
- Obstacles: red

## Definition of Done
- The game starts from a menu, can be played, and the Game Over screen shows the score.
- Restart works without reloading Unity.
- The game runs in a WebGL build.

## Out of scope (for now)
- Levels
- Saves / high score persistence
- Sound (maybe later)
