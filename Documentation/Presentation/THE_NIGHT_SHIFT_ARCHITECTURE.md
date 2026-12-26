# THE NIGHT SHIFT — System Architecture & Diagrams

This document provides the verified technical diagrams for **THE NIGHT SHIFT** (`NightShift`), based directly on the C# scripts and scenes in `Assets/NightShiftAI/`.

---

## 1. High-Level System Architecture

```mermaid
flowchart LR
    subgraph Input["Unity Input System (activeInputHandler = 1)"]
        KB["Keyboard (WASD, Shift, E, F, Q, ESC)"]
        MS["Mouse (Delta Look & UI Pointer)"]
    end

    subgraph Player["Player GameObject"]
        FPS["SimpleFPSController\n(Movement, Look, Head-Bob, Flashlight)"]
        INT["PlayerInteractor\n(3.2m Camera Raycast on E)"]
        SEAL["SpiritSeal\n(3 Charges, Q Stun/Banish)"]
        CAM["Player Camera + SpotLight + BurstLight"]
    end

    subgraph World["Hospital World & Interactables"]
        DOOR["SimpleDoor (x3)"]
        FILE["PatientFile (x3)"]
        NOTE["InspectableNote (Reception Memo)"]
        PICK["SpiritSealPickup (Room 102)"]
        EXIT["HospitalExit (Locked -> Unlocked)"]
    end

    subgraph AI["Hospital Ghost GameObject"]
        WAKE["GhostWake (12s Delay / Early Wake)"]
        GAI["GhostAI (NavMeshAgent, Sight/Hearing,\nFlashlight Exposure, Stun, Defeat)"]
    end

    subgraph Core["Managers & UI"]
        GM["NightShiftGameManager\n(Objectives, HUD, Pause, Jumpscare, Win/Lose)"]
        HEM["HorrorEventManager\n(Light Surges, Door Events, Apparitions)"]
        SET["GameSettings\n(PlayerPrefs: Volume, Sens, Fullscreen)"]
        UI["uGUI Canvas + InputSystemUIInputModule"]
    end

    KB --> FPS
    KB --> INT
    KB --> SEAL
    KB --> GM
    MS --> FPS
    MS --> UI

    FPS --> CAM
    INT --> DOOR
    INT --> FILE
    INT --> NOTE
    INT --> PICK
    INT --> EXIT

    PICK --> SEAL
    SEAL -->|"StunAndBanish()"| GAI
    FPS -->|"IsFlashlightOn & FlashlightTransform"| GAI

    FILE -->|"CollectFile()"| GM
    EXIT -->|"CanEscape() / EndGame(true)"| GM
    GAI -->|"TriggerJumpscare() -> EndGame(false)"| GM
    GM -->|"OnFileCollected()"| HEM
    HEM --> WAKE
    HEM --> GAI
    HEM --> DOOR
    HEM --> EXIT
    GM --> UI
    SET --> GM
```

---

## 2. Complete Gameplay Flowchart (Start to Finish)

```mermaid
flowchart TD
    A["Launch Application"] --> B["MainMenu.unity\nMainMenuController"]
    B -->|"Settings"| C["SettingsPanel\n(Volume, Sensitivity, Fullscreen via GameSettings)"]
    C -->|"Back"| B
    B -->|"Quit"| Z["Application.Quit()"]
    B -->|"Play"| D["Load NightShift_Hospital.unity\nNightShiftGameManager.Awake()"]

    D --> E["Player Spawns in Reception\nGhost Hidden (GhostWake 12s Timer)"]
    E --> F["Explore Hospital\nWASD + Shift + Mouse + F (Flashlight)"]

    F --> G{"Interact [E]?"}
    G -->|"Reception Memo"| H["InspectableNote.Inspect()\nHints at Room 102 Spirit Seal"]
    G -->|"Room Door"| I["SimpleDoor.Toggle()\nHinged Swing + Creak"]
    G -->|"Spirit Seal Pickup"| J["SpiritSealPickup.Collect()\nGrants 3 Charges [Q]"]
    G -->|"Patient File"| K["PatientFile.Collect()\nNightShiftGameManager.CollectFile()"]

    K --> L["HorrorEventManager.OnFileCollected()"]
    L -->|"1/3 Files"| L1["Light Surge + Distant Footsteps\nGhost Wakes & Stalks Corridor End"]
    L -->|"2/3 Files"| L2["Light Surge + Random Door Toggle\nGhost Appears Behind Player"]
    L -->|"3/3 Files"| L3["Emergency Red Lights + Exit Unlocks\nGhost Enters Aggressive Hunt"]

    E -->|"12s Elapsed"| M["GhostWake.WakeNow()\nGhostAI Active"]
    M --> N{"Ghost Encounter"}
    N -->|"Q (Spirit Seal)"| O["Ghost Stunned 2.2s -> Vanishes 12s"]
    N -->|"Flashlight Aimed 3s"| P["Ghost Weakens While Chasing ->\n'THE ENTITY HAS BEEN BANISHED'"]
    N -->|"Ghost Reaches <= 1.35m"| Q["TriggerJumpscare() ->\nGAME OVER (Restart / Main Menu)"]

    L3 --> R["Player Reaches Emergency Exit [E]"]
    R --> S["HospitalExit.TryEscape() ->\nYOU ESCAPED (Restart / Main Menu)"]
```

---

## 3. Ghost AI State Machine (`GhostAI.cs` & `GhostWake.cs`)

```mermaid
stateDiagram-v2
    [*] --> Dormant: "GhostWake.Start()\nRenderers, Collider, NavMeshAgent, GhostAI disabled"
    Dormant --> Patrolling: "12s elapsed OR File 1 collected\nGhostWake.WakeNow()"

    Patrolling --> Chasing: "Line-of-sight <= 11m OR\nRunning player <= 4.5m"
    Chasing --> Patrolling: "Distance >= 17m OR\nOut of sight >= 5s"

    Patrolling --> Vanished: "22s patrolling unseen\nVanishFor(3.5s)"
    Vanished --> Patrolling: "Timer <= 0\nWarp to patrol point"

    Patrolling --> StalkEncounter: "HorrorEventManager File 1/2\nForceAppearAt(..., stalkOnly=true)"
    StalkEncounter --> Vanished: "Player <= 6m OR 4.5s elapsed\nVanishFor(5.0s)"

    Patrolling --> Stunned: "Spirit Seal [Q] <= 12m\nStunAndBanish(2.2s, 12s)"
    Chasing --> Stunned: "Spirit Seal [Q] <= 12m"
    StalkEncounter --> Stunned: "Spirit Seal [Q] <= 12m"
    Stunned --> Vanished: "2.2s stun ends\nVanishFor(12s)"

    Chasing --> Jumpscare: "Distance <= 1.35m\nTriggerJumpscare()"
    Jumpscare --> [*]: "EndGame(false)"

    Patrolling --> Defeated: "Flashlight exposure >= 3.0s\nDefeatGhost()"
    Chasing --> Defeated: "Flashlight exposure >= 3.0s\n(keeps chasing while burning)"
    StalkEncounter --> Defeated: "Flashlight exposure >= 3.0s"
    Defeated --> [*]: "Permanent for session\n'THE ENTITY HAS BEEN BANISHED'"
```

---

## 4. Script Relationship Matrix

| Script | Folder | Key References Held | Calls Into | Called By |
|---|---|---|---|---|
| `NightShiftGameManager` | Runtime | `SimpleFPSController`, `PlayerInteractor`, `SpiritSeal`, `HorrorEventManager`, UI elements | `HorrorEventManager.OnFileCollected()`, `SceneManager.LoadScene()`, `GameSettings.ApplyAll()` | `PatientFile`, `HospitalExit`, `GhostAI`, `SpiritSeal`, UI Buttons |
| `SimpleFPSController` | Runtime | `CharacterController`, `Transform cameraPivot`, `Light flashlight`, `AudioSource` | `NightShiftGameManager.IsGameplayBlocked`, `GameSettings.MouseSensitivity` | Unity `Update()`, `GhostAI` (reads `IsFlashlightOn`, `IsRunning`, `FlashlightTransform`) |
| `PlayerInteractor` | Runtime | `Camera playerCamera`, `SpiritSeal` | `SimpleDoor.Toggle()`, `PatientFile.Collect()`, `SpiritSealPickup.Collect()`, `InspectableNote.Inspect()`, `HospitalExit.TryEscape()` | Unity `Update()`, `NightShiftGameManager.RefreshHUD()` |
| `SpiritSeal` | Runtime | `Light sealBurstLight`, `AudioSource` | `GhostAI.StunAndBanish()`, `NightShiftGameManager.TriggerScreenFlash()` / `ShowTemporaryMessage()` | Unity `Update()`, `SpiritSealPickup.Collect()` |
| `GhostAI` | Runtime | `NavMeshAgent`, `Transform player`, `Transform[] patrolPoints`, `SimpleFPSController` | `NightShiftGameManager.TriggerJumpscare()` / `ShowTemporaryMessage()` | `GhostWake`, `HorrorEventManager`, `SpiritSeal` |
| `GhostWake` | Runtime | `GhostAI`, `NavMeshAgent`, `Collider`, `Renderer[]`, `Light[]` | `GhostAI` (enables/disables component) | Unity `Start()` / `Update()`, `HorrorEventManager` |
| `HorrorEventManager` | Runtime | `LightFlicker[]`, `SimpleDoor[]`, `GhostAI`, `GhostWake`, `HospitalExit` | `LightFlicker.TriggerSurge()` / `SetEmergencyTint()`, `SimpleDoor.SetOpen()`, `HospitalExit.UnlockExit()`, `GhostAI.ForceAppearAt()` / `AppearBehindPlayer()` | `NightShiftGameManager.CollectFile()` |
| `MainMenuController` | Runtime | `GameObject mainPanel`, `settingsPanel`, Sliders, Toggle | `GameSettings`, `SceneManager.LoadScene()`, `Application.Quit()` | uGUI Button/Slider/Toggle events |
