# Collector: Implementation Plan

The game design is in [GAME.md](GAME.md). Project rules are in [CLAUDE.md](CLAUDE.md).

## Architecture
- One scene: `Assets/Scenes/Collector.unity`.
- A `GameManager` switches the game states (Menu / Playing / GameOver) without reloading the scene.
- Restart = reset state + destroy spawned objects + move the player back to the center.
- Objects are identified by component (`Collectible`, `Obstacle`), so no new tags or layers are needed. The existing `Player` layer is reused.
- `Time.timeScale` is not used for pausing. On Game Over, the spawners and player movement are disabled and obstacles are stopped.

### Scripts (`Assets/Scripts/Collector/`)
| Script | Responsibility |
|---|---|
| `GameManager` | State machine (Menu/Playing/GameOver): `StartGame()`, `GameOver()`, `ReturnToMenu()`, `ResetGame()`. Raises `event Action<GameState> StateChanged` |
| `ScoreKeeper` | Score value: `Add(int)`, `Reset()`, `event Action<int> ScoreChanged` |
| `TopDownPlayerMovement` | Reads `Player/Move` and sets `Rigidbody2D.linearVelocity` (gravityScale 0, rotation frozen). Enabled only while Playing |
| `PlayerCollisionHandler` | `OnTriggerEnter2D`: `Collectible` → add score and respawn the item; `Obstacle` → `GameManager.GameOver()` |
| `Collectible` | Marker component on an item |
| `Obstacle` | Constant-speed movement. Bounces off walls (Rigidbody2D + PhysicsMaterial2D with bounciness 1 and friction 0) |
| `ItemSpawner` | Keeps K items on the field. `Clear()` |
| `ObstacleSpawner` | Spawn timer with a difficulty curve (interval and speed over time), safe radius around the player. `Clear()` |
| `SpawnPositionPicker` | Plain C# logic: a random point inside the bounds, with retries. Rejects points near the player or overlapping other objects |
| `ArenaBounds` | Computes the bounds from the orthographic camera and places 4 `BoxCollider2D` walls |
| `UIController` | Shows and hides the Menu / HUD / GameOver panels on `StateChanged`. Its buttons call `GameManager` |

### Editor tooling
`Assets/Scripts/Editor/CollectorSceneBuilder.cs` (menu **Tools → Create Collector Scene**) follows the same pattern as `PlayerSceneBuilder.cs`. It creates:
- the camera, arena walls, player, spawners and GameManager
- a Canvas with 3 panels, and an EventSystem with **`InputSystemUIInputModule`** (not StandaloneInputModule)
- the item and obstacle prefabs in `Assets/Prefabs/`

## TODO list
Each task takes 15–30 min (the estimate in minutes is in brackets) and ends with a **Check** you can do in the Editor. Each finished task is a candidate for its own commit. Tick the boxes as you go.

### Phase 0: Docs
- [x] 0.1 Write GAME.md and PLAN.md [15]

### Phase 1: Player and arena
- [ ] 1.1 `TopDownPlayerMovement`: read `Player/Move`, set `linearVelocity`, gravityScale 0, freeze rotation [20]
  - Check: a test object made by hand moves in 8 directions.
- [ ] 1.2 `ArenaBounds`: compute the bounds from the ortho camera, create 4 `BoxCollider2D` walls [20]
  - Check: the player stops at every screen edge.
- [ ] 1.3 `CollectorSceneBuilder` v1: camera, arena, player → `Assets/Scenes/Collector.unity` [30]
  - Check: Tools → Create Collector Scene gives a playable scene.

### Phase 2: Items and score
- [ ] 2.1 `SpawnPositionPicker` (plain C#): random point in bounds, retries, safe radius, overlap check [25]
  - Check: a gizmo or log shows 20 picked points, all valid.
- [ ] 2.2 `Collectible` + item prefab (yellow, trigger collider), created by the builder [15]
  - Check: the prefab exists in `Assets/Prefabs/`.
- [ ] 2.3 `ItemSpawner`: keep K items on the field, `Clear()` [20]
  - Check: K items appear in free spots.
- [ ] 2.4 `ScoreKeeper` + `PlayerCollisionHandler` (item branch) [20]
  - Check: a pickup removes the item, spawns a new one, and logs score +1.

### Phase 3: Obstacles
- [ ] 3.1 `Obstacle` + prefab: constant speed, bouncy PhysicsMaterial2D (bounciness 1, friction 0) [20]
  - Check: one obstacle keeps bouncing around the arena without slowing down.
- [ ] 3.2 `ObstacleSpawner`: spawn timer, safe radius around the player, `Clear()` [20]
  - Check: obstacles never appear on top of the player.
- [ ] 3.3 Difficulty curve: spawn interval and speed over time, with caps (`AnimationCurve` or min/max + ramp time) [15]
  - Check: after ~60 s, obstacles spawn more often and move faster.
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
- [ ] 5.1 `GameManager.ResetGame()`: clear the spawners, reset the score, the player position and the difficulty timer. Stop obstacles on Game Over [25]
  - Check: 5 restarts in a row leave no leftover objects and no Console errors.
- [ ] 5.2 Polish pass: tune speeds, number of items K, safe radius, colors [20]
  - Check: the first 30 s of a session feel fair.

### Phase 6: Tests (EditMode)
- [ ] 6.1 Runtime `Assets/Scripts/Collector/Collector.asmdef` (references `Unity.InputSystem`, `Unity.TextMeshPro`) + `Assets/Tests/EditMode/Collector.Tests.asmdef` [20]
  - Check: the project compiles and the Test Runner sees the test assembly.
- [ ] 6.2 Tests for `ScoreKeeper` and the difficulty curve [20]
  - Check: green in the Test Runner or in batch mode.
- [ ] 6.3 Tests for `SpawnPositionPicker`: the point is inside the bounds and outside the safe radius, and the picker gives up after N tries [25]
  - Check: green.

### Phase 7: WebGL
- [ ] 7.1 Build Profiles → WebGL, with `Collector.unity` as the only scene. The user does this, because it changes `EditorBuildSettings.asset` [15]
  - Check: the build profile lists the scene.
- [ ] 7.2 First WebGL build (compression Disabled, or Gzip + Decompression Fallback) [30]
  - Check: the build finishes without errors.
- [ ] 7.3 Run the build in a browser through a local server and play the full loop, including restart [15]
  - Check: all three Definition of Done items in GAME.md are met.

## Risks / notes
- **UI + new Input System:** the EventSystem needs `InputSystemUIInputModule`, otherwise the buttons don't respond.
- **Spawn safety:** if no free spot is found after N attempts, skip that spawn. Never place an object on top of the player.
- **ProjectSettings:** build scenes and WebGL player settings are changed only by the user, or with their permission (see CLAUDE.md).
- **Old prototype:** `PlayerMovement.cs`, `PlayerSceneBuilder.cs` and `PlayerTest.unity` are platformer-specific. They are left as they are and are not used by Collector.
