# Royal Runner

Royal Runner is a 3D endless-runner game built with Unity. Move through a procedurally generated level, collect coins, and avoid obstacles.

## Requirements

- Unity 6 (6000.0.72f1)

## Open and play

1. Open Unity Hub and choose **Add project from disk**.
2. Select the repository folder.
3. Open the project with Unity 6000.0.72f1.
4. Open `Assets/Scenes/Scene 0.unity` and press **Play**.

The scene is also configured as the project's startup scene.

## Controls

Use **W**, **A**, **S**, and **D** to move forward, left, backward, and right.

## Gameplay

- Collect coins to increase your score.
- Collect apples to increase the level speed.
- Colliding with obstacles slows the level down.

## Project structure

- `Assets/Scenes/` — playable scenes
- `Assets/Scripts/Player/` — player movement and collision handling
- `Assets/Scripts/Proceduaral Generation/` — level chunks and obstacle spawning
- `Assets/Scripts/Pickups/` — coin and apple pickup behavior
- `Packages/manifest.json` — Unity package dependencies
- `ProjectSettings/` — Unity project and editor settings
