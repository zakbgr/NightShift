# THE NIGHT SHIFT — Three-Student Presentation & Live Demo Plan

This presentation is divided into **3 balanced sections (~4–5 minutes each, ~13–15 minutes total)** so all three students share an equal technical and speaking workload.

---

## Student 1 — Concept, Story, Environment & Project Architecture
- **Presentation Title:** *"THE NIGHT SHIFT: Concept, Abandoned Hospital Design & Project Architecture"*
- **Topics:** Game idea & genre, story & environmental clues, target audience & scope, Unity 6.3 URP setup, procedural audio/textures, folder structure, and how the 3 subsystems connect.
- **Relevant Scripts:** `NightShiftAutoBuilder.cs`, `NightShiftTextureGenerator.cs`, `NightShiftAudioGenerator.cs`, `InspectableNote.cs`.
- **Must Understand Technically:** Why URP Lit materials (`_BaseMap`, `_BaseColor`) and `HorrorVolumeProfile.asset` were used, how `NavMeshSurface.BuildNavMesh()` enables AI pathfinding, and how the Editor builder generates scenes offline.
- **Demonstrates in Unity:** Launches `MainMenu.unity`, opens Settings, starts `NightShift_Hospital.unity`, walks through Reception, reads the `Night Shift Memo`, and points out the URP lighting, fog, and procedural textures.

### Speaking Script (Student 1)
> "Good afternoon. Today we are presenting **THE NIGHT SHIFT**, a first-person 3D psychological horror game built in **Unity 6.3 LTS** with **C#** and the **Universal Render Pipeline (URP)**.
>
> The premise is simple and focused: you are working a night shift inside an abandoned, evacuated hospital. Your goal is to explore the reception, main corridor, and three patient rooms—101, 102, and 103—collect **three Patient Files**, survive a supernatural entity, unlock the **Emergency Exit**, and escape.
>
> We designed this specifically as a 5-to-10-minute student project. Instead of relying on paid external assets, we wrote Editor scripts—`NightShiftTextureGenerator` and `NightShiftAudioGenerator`—that generate 10 surface textures and 16 WAV sound effects offline. `NightShiftAutoBuilder` assembles the hospital geometry, bakes the `NavMeshSurface` for AI navigation, and configures exponential fog and a URP `VolumeProfile` for atmosphere.
>
> Our architecture separates responsibilities into three clean layers: **Player Systems** (movement, raycast interaction, flashlight, Spirit Seal), **Ghost & Horror Systems** (`GhostAI`, `GhostWake`, `HorrorEventManager`), and **Game Management & UI** (`NightShiftGameManager`). Next, [Student 2] will explain how the player moves and interacts with the world."

---

## Student 2 — Player Systems, Interactions, Flashlight & Spirit Seal
- **Presentation Title:** *"Player Control, Raycast Interactions & Defensive Mechanics"*
- **Topics:** Unity Input System (`activeInputHandler = 1`), `CharacterController` movement & head-bob, `PlayerInteractor` raycasting (`[E]`), `SimpleDoor`, `PatientFile`, `SpiritSeal` (`[Q]`), and `MainMenuController` / `GameSettings`.
- **Relevant Scripts:** `SimpleFPSController.cs`, `PlayerInteractor.cs`, `SimpleDoor.cs`, `PatientFile.cs`, `SpiritSeal.cs`, `SpiritSealPickup.cs`, `GameSettings.cs`, `MainMenuController.cs`.
- **Must Understand Technically:** Why `UnityEngine.InputSystem` (`Keyboard.current`, `Mouse.current`) is used instead of legacy `Input.GetAxis`, how `Physics.Raycast` identifies targets via `GetComponentInParent<T>()`, and how `SpiritSeal` scans `FindObjectsByType<GhostAI>()` with 3 charges.
- **Demonstrates in Unity:** Demonstrates `WASD` + `Shift` sprint, `F` flashlight toggle, opening a hinged door with `E`, collecting `Patient File #101`, picking up the **Spirit Seal** in Room 102, and activating `[Q]` to show the flash, HUD charge update, and ghost stun.

### Speaking Script (Student 2)
> "Thank you. I will explain how the player moves, interacts, and defends themselves.
>
> Because our project uses Unity's new **Input System** (`activeInputHandler = 1`), `SimpleFPSController` reads `Keyboard.current` and `Mouse.current` directly. Movement uses a `CharacterController` with a walk speed of `3.2`, sprint speed of `5.4`, gravity, and synchronized footstep audio with subtle camera head-bob.
>
> For interactions, `PlayerInteractor` casts a `3.2`-meter ray from the camera center every frame. It checks `GetComponentInParent` for `SimpleDoor`, `PatientFile`, `SpiritSealPickup`, `InspectableNote`, or `HospitalExit`, updates the HUD prompt, and triggers the action when the player presses `E`.
>
> Finally, the player has two defensive tools. First, `F` toggles the `Spot` flashlight. Second, in Room 102 the player can pick up the **Spirit Seal**, which has **3 charges**. Pressing `Q` triggers `SpiritSeal.ActivateSeal()`, creating a cyan light burst and scanning all `GhostAI` instances within `12` meters to stun the ghost for `2.2` seconds and banish it for `12` seconds. Now [Student 3] will explain how the Ghost AI, horror events, and game loop work."

---

## Student 3 — Ghost AI, Horror Events, Game Manager & Ending
- **Presentation Title:** *"Ghost AI, Flashlight Defeat, Horror Events & Game Completion"*
- **Topics:** `GhostWake` delay, `GhostAI` `NavMeshAgent` patrol & sight/hearing detection, stalk/behind-player encounters, **non-stopping flashlight exposure defeat**, `HorrorEventManager` progression, `NightShiftGameManager` win/lose & jumpscare, and testing/limitations.
- **Relevant Scripts:** `GhostAI.cs`, `GhostWake.cs`, `HorrorEventManager.cs`, `LightFlicker.cs`, `NightShiftGameManager.cs`, `HospitalExit.cs`, `NightShiftUIBuilder.cs`.
- **Must Understand Technically:** How `GhostAI` combines `NavMeshAgent` with `Physics.Linecast` sight checks, why flashlight exposure runs in `UpdateFlashlightExposure()` without stopping movement, how `IsDefeated` prevents respawns, and how `NightShiftGameManager` manages `Time.timeScale` and `EndGame(won)`.
- **Demonstrates in Unity:** Lets the ghost chase the player, aims the flashlight continuously for `3` seconds while backing away until `"THE ENTITY HAS BEEN BANISHED"` appears, collects the 3rd file to trigger red emergency lights and unlock the exit, and escapes (`YOU ESCAPED`) — then briefly shows `Pause` (`ESC`) or `Game Over` if time permits.

### Speaking Script (Student 3)
> "Thanks. I will cover the Ghost AI, scripted horror events, and game completion.
>
> At the start of the shift, `GhostWake` hides the ghost for `12` seconds—or until the first file is collected—so the player can explore safely at first. Once awake, `GhostAI` patrols 5 waypoints using a `NavMeshAgent`. It detects the player by line-of-sight within `11` meters or by hearing footsteps when sprinting within `4.5` meters.
>
> To defeat the ghost permanently, `UpdateFlashlightExposure()` checks if the flashlight is on, within `12` meters, within a `30`-degree half-angle, and unobstructed by walls. Crucially, the ghost **keeps chasing** while burning and shaking under the light—if the player holds the beam for `3` seconds, `DefeatGhost()` permanently banishes it for the session.
>
> Meanwhile, `HorrorEventManager` escalates tension on each collected file: File 1 surges the lights and triggers a corridor stalk; File 2 toggles a random door and spawns a brief behind-player apparition; File 3 turns corridor lights red and unlocks `HospitalExit`. Finally, `NightShiftGameManager` tracks the `0/3` objective, runs the `0.72`-second jumpscare on catch, and handles Pause, Victory, and Game Over screens. Thank you—we are ready for your questions."

---

## Live Demonstration Plan & Backup Contingencies

| Step | Performer | Action in Unity | Expected Result | System Demonstrated | Backup if Something Fails |
|---|---|---|---|---|---|
| 1 | Student 1 | Open `MainMenu.unity`, press Play, click Settings, then Play | Menu loads, Settings sliders adjust volume/sensitivity, `NightShift_Hospital` loads | `MainMenuController`, `GameSettings` | Open `NightShift_Hospital.unity` directly and press Play |
| 2 | Student 1 | Read `Night Shift Memo` (`E`) in Reception | HUD displays memo text hinting at Room 102 | `InspectableNote`, `PlayerInteractor` | Explain the memo text from `NightShiftAutoBuilder.cs` |
| 3 | Student 2 | Move (`WASD` + `Shift`), toggle `F`, open Room 101 door (`E`), collect File #101 (`E`) | Smooth FPS movement, flashlight cone, hinged door swing, HUD `1 / 3` | `SimpleFPSController`, `SimpleDoor`, `PatientFile` | Show `Player` Inspector references |
| 4 | Student 2 | Enter Room 102, pick up Spirit Seal (`E`), press `Q` near ghost | HUD shows `3 / 3 [Q]`, then `2 / 3 [Q]`; ghost freezes 2.2s and vanishes | `SpiritSealPickup`, `SpiritSeal` | Explain `ActivateSeal()` code path |
| 5 | Student 3 | Aim flashlight (`F` ON) at chasing ghost for ~3 seconds | Ghost keeps chasing while shaking/flickering, then `"THE ENTITY HAS BEEN BANISHED"` | `GhostAI.UpdateFlashlightExposure()`, `DefeatGhost()` | Explain `flashlightExposure` threshold in `GhostAI.cs` |
| 6 | Student 3 | Collect File #103, interact with green Emergency Exit (`E`) | Lights turn red, exit unlocks, `"YOU ESCAPED"` screen appears | `HorrorEventManager`, `HospitalExit`, `NightShiftGameManager` | Show `NightShiftGameManager.EndGame()` |
