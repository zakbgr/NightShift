# THE NIGHT SHIFT (`NightShiftAI`)

A university-level 3D first-person psychological horror game built in **Unity 6.3 LTS (`6000.3.28f1`)** using **Universal Render Pipeline (URP)**, **Unity Input System**, and **Unity AI Navigation (`NavMesh`)**.

## Story & Objective
You are working the night shift in an abandoned hospital. Explore the reception, main corridor, and three patient rooms (`101`, `102`, `103`), read clues, find the **Spirit Seal**, collect all **3 Patient Files**, unlock the **Emergency Exit**, and escape alive.

## Controls
- **Move:** `W A S D` or Arrow Keys
- **Run:** Hold `Left Shift`
- **Look:** Mouse
- **Toggle Flashlight:** `F`
- **Interact (Doors / Files / Notes / Spirit Seal / Exit):** `E`
- **Activate Spirit Seal (Stun & Banish Ghost):** `Q` (3 charges, found in Room 102)
- **Pause / Settings:** `ESC`

## How to Generate & Play in Unity Editor
1. Open the project in **Unity 6000.3.28f1**.
2. In the top menu bar, click:
   **`Night Shift AI > Build Complete Horror Game`**
   This automatically generates:
   - 16 offline procedural `.wav` audio clips in `Assets/NightShiftAI/Audio/`
   - 10 offline procedural `.png` textures in `Assets/NightShiftAI/Textures/`
   - URP-compatible materials in `Assets/NightShiftAI/Materials/`
   - `Assets/NightShiftAI/HorrorVolumeProfile.asset` (Vignette, Bloom, Film Grain, Color Adjustments)
   - `Assets/NightShiftAI/Scenes/MainMenu.unity`
   - `Assets/NightShiftAI/Scenes/NightShift_Hospital.unity` (with baked `NavMeshSurface`)
   - Build Settings with `MainMenu` (index 0) and `NightShift_Hospital` (index 1).
3. Open `Assets/NightShiftAI/Scenes/MainMenu.unity` and press **Play**.

## How to Build Windows Executable (`.exe`)
1. In Unity Editor, click **`Night Shift AI > Build Windows (.exe)`**.
2. The executable is generated at `Builds/Windows/NightShift.exe`.

## Project Architecture (Easy to Explain)
All custom scripts live in `Assets/NightShiftAI/`:

### Runtime (`Assets/NightShiftAI/Runtime/`)
- `GameSettings.cs` — Saves and applies Master Volume, Mouse Sensitivity, and Fullscreen via `PlayerPrefs`.
- `MainMenuController.cs` — Handles Main Menu navigation (`Play`, `Settings`, `Quit`).
- `NightShiftGameManager.cs` — Tracks collected files (`0 / 3`), updates the uGUI HUD & Spirit Seal indicator, runs screen flashes and jumpscare camera lock, handles Pause (`ESC`), Game Over, and Victory screens.
- `SimpleFPSController.cs` — First-person movement, running, mouse look, head-bob, footsteps, and flashlight toggle using `UnityEngine.InputSystem`.
- `PlayerInteractor.cs` — Camera raycast for `[E]` interaction prompts and triggering doors, files, notes, Spirit Seal pickup, and the exit.
- `SpiritSeal.cs` & `SpiritSealPickup.cs` — Supernatural defence mechanic (`Q` key, 3 charges) that flashes, stuns, and temporarily banishes the ghost.
- `InspectableNote.cs` — Environmental storytelling notes/clues (e.g. Reception Memo).
- `SimpleDoor.cs` — Hinged door rotation with creak audio.
- `PatientFile.cs` — Collectible patient dossier with narrative description and pickup audio.
- `HospitalExit.cs` — Locked/unlocked exit door with status light (red -> green) and escape trigger.
- `GhostAI.cs` — `NavMeshAgent` patrol, sight/hearing chase, corridor stalk & behind-player encounters, Spirit Seal stun/banish, proximity breathing/heartbeat, and jumpscare trigger.
- `GhostWake.cs` — Keeps the ghost hidden at start until the delay elapses or the first file is collected.
- `HorrorEventManager.cs` — Triggers light surges, strange door movements, distant footsteps, ghost appearances, and emergency lighting as files are collected.
- `LightFlicker.cs` — Perlin-noise fluorescent flicker and scripted power surges.

### Editor (`Assets/NightShiftAI/Editor/`)
- `NightShiftAutoBuilder.cs` — One-click scene generator, validator, and Windows `.exe` builder.
- `NightShiftUIBuilder.cs` — Builds the uGUI Main Menu, HUD, Pause, and End Game canvases.
- `NightShiftAudioGenerator.cs` — Generates 16 offline `.wav` sound effects.
- `NightShiftTextureGenerator.cs` — Generates 10 offline `.png` hospital textures and decals.
