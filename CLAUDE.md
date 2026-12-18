# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

Unity 6 (editor `6000.4.5f1`) 2D project on the Universal Render Pipeline (URP 17.4). Study project for a 2D platformer. Scripts go in `Assets/Scripts/` (no `.asmdef` yet, so everything compiles into `Assembly-CSharp`).

## Rules

- Use the Input System, not the legacy Input Manager (`UnityEngine.Input`).
- Scripts go in `Assets/Scripts/`.
- Naming: `PascalCase` for classes, `_camelCase` for private fields (including `[SerializeField] private`).
- Don't change `.meta` files or anything in `ProjectSettings/` unless the user asks.
- Before big changes (new systems, refactors across files, scene/prefab restructuring), present a plan and wait for approval.

## Commands

There is no build or lint script. Code is compiled by the Unity Editor. With the Editor closed, these batch-mode commands work (Git Bash):

```bash
UNITY="/c/Program Files/Unity/Hub/Editor/6000.4.5f1/Editor/Unity.exe"

# Compile check: open, import, exit. Errors are in the log
"$UNITY" -batchmode -nographics -quit -projectPath . -logFile Logs/compile.log

# Run tests (Unity Test Framework 1.6): -testPlatform EditMode | PlayMode
"$UNITY" -batchmode -nographics -projectPath . -runTests -testPlatform EditMode \
  -testResults Logs/test-results.xml -logFile Logs/tests.log

# Run a single test or fixture
... -runTests -testPlatform EditMode -testFilter "Namespace.ClassName.MethodName"
```

Batch mode fails if the project is already open in the Editor. In that case, ask the user to check the Console or run tests in Window → General → Test Runner. No tests exist yet. Test assemblies need their own `.asmdef` that references `UnityEngine.TestRunner` / `UnityEditor.TestRunner`.

## Input

The project uses the **new Input System only** (`com.unity.inputsystem`). Don't use `UnityEngine.Input`. Actions come from the project-wide asset `Assets/InputSystem_Actions.inputactions` (set in Project Settings → Input System Package). Read them via `InputSystem.actions.FindAction("Player/Move")`. The `Player` map has Move, Look, Attack, Interact, Crouch, Jump, Previous, Next, Sprint.

## Physics / layers

- Physics is 2D (`Rigidbody2D`, `Physics2D`). Unity 6 API: use `rb.linearVelocity`, not the removed `rb.velocity`.
- Ground checks rely on dedicated layers. The player must not share a layer with the ground, so use separate `Player` and `Ground` layers. Layers are stored in `ProjectSettings/TagManager.asset`.

## Version control

- Commit `.meta` files together with their assets. Unity creates them on import, so a new script has no `.meta` until the Editor has opened the project. Never hand-edit GUIDs.
- `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `*.csproj` and `*.sln` are generated and git-ignored.
- Scenes (`Assets/Scenes/*.unity`) and `ProjectSettings/*.asset` are YAML. The Editor often rewrites them with incidental changes such as new serialized fields. Changing them by hand is fragile, so prefer to describe Editor steps or write editor scripts.
- Comments and inspector headers in existing scripts are in Ukrainian. Keep that style when editing them.
