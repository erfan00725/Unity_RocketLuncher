# 🚀 RocketLuncher

A physics-based rocket lander built with **Unity 6**. Pilot a rocket using thrust and rotation, navigate past moving hazards, and touch down on the landing pad — just don't crash!

Built as part of the **GameDev.tv Summer Bootcamp 2026**.

## 🎮 Gameplay

- Thrust up and rotate side-to-side using real physics forces (`Rigidbody`).
- Land safely on the **landing pad** to advance to the next level.
- Touch any **obstacle** and the rocket explodes — the level resets and you try again.
- Levels loop back to the first one after the final landing.
- Reaction particles and engine audio respond to your input in real time.

## 🕹️ Controls

| Action | Key |
|---|---|
| Main thruster (up) | `Space` |
| Rotate left / right | `A` / `D` (or arrow keys) |

## ✨ Features

- **Rigidbody-driven flight** — relative force for thrust, torque for rotation in `FixedUpdate`.
- **Level progression** — scene-based levels loaded via build index (`Scene_01`, `Scene_02`).
- **Interactive level elements**:
  - Trigger-activated **moving platforms** (with optional looping ping-pong).
  - Trigger-activated **falling objects** that wake from kinematic sleep.
  - Ping-pong **scaling, rotating, and moving hazards** — all frame-rate independent.
- **Smooth camera follow** with interpolated tracking.
- **Feedback systems** — main/side thruster particles, explosion & success VFX, and per-engine audio state management.

## 🧩 Script Overview

| Script | Responsibility |
|---|---|
| `RocketPlayer` | Win/lose detection via collisions, explosion handling, level loading/retry. |
| `PlayerMovement` | Applies thrust and rotation forces to the rigidbody. |
| `InputController` | Polls the Jump/Horizontal axes and exposes them to other components. |
| `AudioManager` | Plays/pauses main and side engine audio based on input. |
| `ParticleManager` | Plays/stops thruster particles based on input direction. |
| `CameraFollow` | Smoothly lerps the camera behind the rocket. |
| `MoveOnTrigger` | Moves a platform to a target when the player enters a trigger (optional loop). |
| `OnPlayerTriggerDetect` | Reusable trigger sensor used to activate level mechanics. |
| `PhysicOnTrigger` | Enables gravity/simulates a rigidbody once its trigger is activated. |
| `TransformMovement` | Configurable ping-pong scale, position, and rotation motion for hazards. |

## 🛠️ Built With

- [Unity 6](https://unity.com/releases/editor/whats-new/6000.5.6) (`6000.5.6f1`) — [Universal Render Pipeline (URP)](https://unity.com/srp/universal-render-pipeline)
- [Cartoon FX Remaster](https://assetstore.unity.com/packages/vfx/particles/cartoon-fx-remaster-free-109565) (JMO Assets) — explosion & thruster VFX
- [Kenney Space Kit](https://kenney.nl/assets/space-kit) — models & environment art

## 🚦 Getting Started

1. Install **Unity 6000.5.6f1** via the [Unity Hub](https://unity.com/download).
2. Clone the repository:
   ```bash
   git clone https://github.com/erfan00725/Unity_RocketLuncher.git
   ```
3. Open the project folder in Unity Hub and let it import all assets.
4. Open `Assets/Scenes/Scene_01.unity` and press **Play**.

## 📁 Project Structure

```
Assets/
├── Scenes/            # Game levels (Scene_01, Scene_02)
├── Scripts/           # Gameplay code (player + level mechanics)
├── Prefabs/           # Player, triggers, music prefabs
├── SFX/               # Audio clips
├── Materials/         # Materials
├── SummerBootCampt2026/  # Course models, textures & particle prefabs
├── kenney_space-kit/  # Kenney asset pack
└── JMO Assets/        # Cartoon FX Remaster (VFX)
```

## 📄 License

Educational project — third-party assets are subject to their respective licenses (Unity Asset Store / Kenney CC0).
