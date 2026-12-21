# Collector: Game Description

## Overview
- **Working title:** Collector
- **Genre:** 2D side-view arcade platformer collector
- **Format:** a single screen, short sessions, play until you lose
- **Platform:** WebGL (browser). It also runs in the Unity Editor.

## Core loop
Run and jump → collect items → avoid obstacles → score goes up → the game gets harder → Game Over → restart.

## Controls
| Action | Keyboard | Gamepad |
|---|---|---|
| Run left / right | A / D or ← / → | Left stick |
| Jump (hold for a higher jump) | Space | South button |
| Sprint | Left Shift | Left stick press |
| Menu buttons | Mouse click, or keyboard navigation + Enter | D-pad + South button |

W / S and ↑ / ↓ do nothing: there is no vertical movement except jumping and falling.
All input goes through the new Input System (`Player/Move`, `Player/Jump`, `Player/Sprint` in `Assets/InputSystem_Actions.inputactions`).

## Arena
- One screen, seen from the side, with a fixed camera.
- A solid floor across the whole width, and 3–4 platforms at heights the player can reach by jumping.
- Invisible walls on the left and right edges and a ceiling on top. There are no pits, so the player cannot fall out.

## Player
- Affected by gravity. Runs left and right, and jumps.
- Jump feel: variable jump height (release early for a shorter jump), coyote time and jump buffer.
- Movement uses the existing `PlayerMovement` script.
- Touching an item collects it. Touching an obstacle ends the game.

## Items
- A small number of items (1–3) are on the field at the same time.
- Each one sits on top of the floor or a platform, at a random X position. An item never appears right next to the player or on top of another item.
- Collecting an item gives **+1 score**, and a new item appears right away.

## Obstacles
- An obstacle appears just outside the left or right edge of the screen, at a random height: floor level, platform level, or in the air.
- It moves horizontally across the screen at a constant speed. It ignores gravity, passes through platforms, and disappears past the opposite edge.
- The player dodges by jumping over it or by moving to another platform.
- **Difficulty grows over time:** obstacles appear more often and move faster, up to a fixed cap.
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
Simple colored sprites (built-in UI sprite):
- Player: blue
- Floor: brown. Platforms: green.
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
