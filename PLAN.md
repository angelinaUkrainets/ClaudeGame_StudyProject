# Collector: Implementation Plan

The game design is in [GAME.md](GAME.md). Project rules are in [CLAUDE.md](CLAUDE.md).

## Architecture
- One scene: `Assets/Scenes/Collector.unity`.
- A `GameManager` switches the game states (Menu / Playing / GameOver) without reloading the scene.
- Restart = reset state + destroy spawned objects + move the player back to the start position.
- Objects are identified by component (`Collectible`, `Obstacle`), so no new tags or layers are needed. The existing `Player` and `Ground` layers are reused.
- `Time.timeScale` is not used for pausing. On Game Over, the spawners and player movement are disabled and obstacles are stopped.

### Scripts (`Assets/Scripts/Collector/`)
| Script | Responsibility |
|---|---|
| `PlayerMovement` (existing, `Assets/Scripts/`) | Running and jumping (coyote time, jump buffer, variable jump height, sprint). Add `OnDisable` (stop, clear input and timers) and `ResetState()` |
| `GameManager` | State machine (Menu/Playing/GameOver): `StartGame()`, `GameOver()`, `ReturnToMenu()`, `ResetGame()`. Raises `event Action<GameState> StateChanged` |
| `ScoreKeeper` | Score value: `Add(int)`, `Reset()`, `event Action<int> ScoreChanged` |
| `PlayerCollisionHandler` | `OnTriggerEnter2D`: `Collectible` → add score and respawn the item; `Obstacle` → `GameManager.GameOver()` |
| `ArenaBounds` | Computes the bounds from the orthographic camera and places the left and right walls and a ceiling, with a 0-friction PhysicsMaterial2D |
| `SpawnSurfacePicker` | Plain C# logic: from a list of surfaces (the `Bounds` of the floor and platforms), picks a surface and an X on it, and returns the point on top + offset. Rejects points near the player or near other items |
| `Collectible` | Marker component on an item |
| `ItemSpawner` | Keeps K items on the field. Gets the surfaces from the Ground-layer colliders. `Clear()` |
| `Obstacle` | Kinematic Rigidbody2D + trigger collider. Moves horizontally with `MovePosition` and destroys itself once it leaves the arena |
| `ObstacleSpawner` | Picks an edge (left or right), a height lane and a direction. Difficulty curve (spawn interval and speed over time). Does not spawn right next to the player. `Clear()` |
| `UIController` | Shows and hides the Menu / HUD / GameOver panels on `StateChanged`. Its buttons call `GameManager` |

### Editor tooling
`Assets/Scripts/Editor/CollectorSceneBuilder.cs` (menu **Tools → Create Collector Scene**) follows the same structure as `PlayerSceneBuilder.cs` (`CreateCamera`, `CreateLevel`, `CreateBlock`, `CreatePlayer`). It creates:
- the camera, floor, platforms, arena walls, player, spawners and GameManager
- a Canvas with 3 panels, and an EventSystem with **`InputSystemUIInputModule`** (not StandaloneInputModule)
- the item and obstacle prefabs in `Assets/Prefabs/`

## TODO list
Each task takes 15–30 min (the estimate in minutes is in brackets) and ends with a **Check** you can do in the Editor. Each finished task is a candidate for its own commit. Tick the boxes as you go.

### Phase 0: Docs
- [x] 0.1 Write GAME.md and PLAN.md (the first, top-down version) [15]
- [x] 0.2 Rewrite GAME.md and PLAN.md as a platformer, remove `TopDownPlayerMovement` [15]

### Phase 1: Player and arena
- [ ] 1.1 `PlayerMovement`: add `OnDisable` (zero velocity, input, jump buffer and coyote timers) and `ResetState()` [15]
  - Check: in PlayerTest, turning the component off mid-run stops the player at once. Jumping works as before.
- [ ] 1.2 `ArenaBounds`: left and right walls and a ceiling from the camera, 0-friction material [20]
  - Check: the player cannot leave the screen, and slides down a wall instead of sticking to it.
- [ ] 1.3 `CollectorSceneBuilder` v1: camera, floor, 3–4 platforms, arena, player → `Assets/Scenes/Collector.unity` [30]
  - Check: Tools → Create Collector Scene gives a playable scene, and every platform can be reached by jumping.

### Phase 2: Items and score
- [ ] 2.1 `SpawnSurfacePicker` (plain C#): random surface, random X on it, point on top + offset, distance checks [25]
  - Check: a gizmo shows 20 picked points, all on top of surfaces and away from the player.
- [ ] 2.2 `Collectible` + item prefab (yellow, trigger collider), created by the builder [15]
  - Check: the prefab exists in `Assets/Prefabs/`.
- [ ] 2.3 `ItemSpawner`: keep K items on the field, `Clear()` [20]
  - Check: K items appear on the floor and on platforms.
- [ ] 2.4 `ScoreKeeper` + `PlayerCollisionHandler` (item branch) [20]
  - Check: a pickup removes the item, spawns a new one, and logs score +1.

### Phase 3: Obstacles
- [ ] 3.1 `Obstacle` + prefab: kinematic, horizontal movement, destroys itself off screen [20]
  - Check: an obstacle crosses the screen and disappears.
- [ ] 3.2 `ObstacleSpawner`: edge, height lane, direction, no spawn next to the player, `Clear()` [25]
  - Check: obstacles come in from both sides at different heights.
- [ ] 3.3 Difficulty curve: spawn interval and speed over time, with caps (`AnimationCurve` or min/max + ramp time) [15]
  - Check: after ~60 s, obstacles come more often and move faster.
- [ ] 3.4 `PlayerCollisionHandler` (obstacle branch) → `Debug.Log("Game Over")` [10]
  - Check: touching an obstacle logs the message exactly once.

### Phase 4: Game states and UI
- [ ] 4.1 `GameManager`: states Menu/Playing/GameOver, `StateChanged` event; enable/disable the player and spawners [25]
  - Check: switching states from the Inspector context menu works.
- [ ] 4.2 Import TMP Essential Resources (user, one click). The builder creates a Canvas + EventSystem with `InputSystemUIInputModule` [20]
  - Check: an empty Canvas appears and the Console shows no Input warnings.
- [ ] 4.3 HUD panel: score text bound to `ScoreChanged` [15]
  - Check: the score updates during play.
- [ ] 4.4 Main Menu panel with a Play button [20]
  - Check: the game starts only after Play is pressed.
- [ ] 4.5 Game Over panel (final score, Restart, Menu). `UIController` switches the panels [25]
  - Check: the full loop works: menu → play → the Game Over screen shows the score.

### Phase 5: Restart without reload
- [ ] 5.1 `GameManager.ResetGame()`: clear the spawners, the score and the difficulty timer; call `PlayerMovement.ResetState()` and move the player back to the start position [25]
  - Check: 5 restarts in a row leave no leftover objects and no Console errors.
- [ ] 5.2 Polish pass: jump height and platform layout, number of items K, obstacle speeds [20]
  - Check: the first 30 s of a session feel fair.

### Phase 6: Tests (EditMode)
- [ ] 6.1 Runtime `Assets/Scripts/Collector/Collector.asmdef` (references `Unity.InputSystem`, `Unity.TextMeshPro`) + `Assets/Tests/EditMode/Collector.Tests.asmdef`. Move `PlayerMovement.cs` **together with its `.meta`** into `Assets/Scripts/Collector/` (the GUID stays the same), so it is in the same assembly as `GameManager` [20]
  - Check: the project compiles, the Test Runner sees the test assembly, and PlayerTest still works.
- [ ] 6.2 Tests for `ScoreKeeper` and the difficulty curve [20]
  - Check: green in the Test Runner or in batch mode.
- [ ] 6.3 Tests for `SpawnSurfacePicker`: the point is on top of a surface and away from the player, and the picker gives up after N tries [25]
  - Check: green.

### Phase 7: WebGL
- [ ] 7.1 Build Profiles → WebGL, with `Collector.unity` as the only scene. The user does this, because it changes `EditorBuildSettings.asset` [15]
  - Check: the build profile lists the scene.
- [ ] 7.2 First WebGL build (compression Disabled, or Gzip + Decompression Fallback) [30]
  - Check: the build finishes without errors.
- [ ] 7.3 Run the build in a browser through a local server and play the full loop, including restart [15]
  - Check: all three Definition of Done items in GAME.md are met.

## Risks / notes
- **Wall friction:** walls with friction make the player stick to them mid-jump, so they use a 0-friction material.
- **Reachable items:** every platform must be reachable by jumping. The layout is checked in 1.3 and 5.2.
- **Fair obstacles:** an obstacle must not appear at the player's height when the player is close to that edge. The spawner checks the distance.
- **UI + new Input System:** the EventSystem needs `InputSystemUIInputModule`, otherwise the buttons don't respond.
- **Spawn safety:** if no free spot is found after N attempts, skip that spawn.
- **ProjectSettings:** build scenes and WebGL player settings are changed only by the user, or with their permission (see CLAUDE.md).
