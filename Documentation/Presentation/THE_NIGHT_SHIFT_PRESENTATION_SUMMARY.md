# THE NIGHT SHIFT — Quick Revision Summary (All 3 Students)

## 1. Project Snapshot
- **Engine:** Unity 6.3 LTS (`6000.3.28f1`), **URP** (`17.3.0`), **New Input System** (`1.20.1`, `activeInputHandler = 1`), **AI Navigation** (`2.0.16`), **uGUI** (`2.0.0`).
- **Scenes:** `Assets/NightShiftAI/Scenes/MainMenu.unity` (index 0) and `NightShift_Hospital.unity` (index 1).
- **Controls:** `WASD` Move | `Shift` Run | `Mouse` Look | `F` Flashlight | `E` Interact | `Q` Spirit Seal | `ESC` Pause.

## 2. Key Scripts to Remember
- **`NightShiftGameManager`:** Singleton (`Instance`). Tracks `collectedFiles / requiredFiles (3)`, updates HUD, handles `Pause`, `TriggerJumpscare()`, and `EndGame(bool won)`.
- **`SimpleFPSController`:** `CharacterController` movement (`3.2` walk / `5.4` run), mouse look, head-bob, footsteps, and `Spot` flashlight toggle (`F`).
- **`PlayerInteractor`:** `3.2m` camera `Physics.Raycast` on `E` for `SimpleDoor`, `PatientFile`, `SpiritSealPickup`, `InspectableNote`, `HospitalExit`.
- **`SpiritSeal`:** `3` charges (`Q`). Scans all `GhostAI` within `12m` -> calls `StunAndBanish(2.2s, 12s)`.
- **`GhostAI`:** `NavMeshAgent` patrol (`1.65`) & chase (`3.15`). Sight (`11m` + `Linecast`) + hearing (`4.5m` when running). Flashlight (`12m`, `30°` half-angle, `3.0s`) weakens ghost *while it keeps chasing*, then calls `DefeatGhost()` (`"THE ENTITY HAS BEEN BANISHED"`).
- **`GhostWake`:** Hides ghost for `12s` at start (or until File 1 is collected).
- **`HorrorEventManager`:** Escalates events on File 1 (light surge + stalk), File 2 (door toggle + behind-player apparition), File 3 (red lights + exit unlock + aggressive hunt).

## 3. Core Unity Concepts Used
- **`MonoBehaviour` (`Awake`, `Start`, `Update`):** Lifecycle callbacks on scripts attached to GameObjects.
- **`Time.deltaTime` / `Time.unscaledDeltaTime`:** Frame-rate independent movement; `unscaledDeltaTime` keeps UI/jumpscare animations running when `Time.timeScale == 0`.
- **`CharacterController`:** Capsule-based FPS collision & movement without rigidbody physics tumbling.
- **`Physics.Raycast` & `Physics.Linecast`:** Ray intersection for `[E]` interactions and line-of-sight checks for Ghost detection & flashlight beam occlusion.
- **`NavMeshSurface` & `NavMeshAgent`:** Baked walkable floor mesh allowing the ghost to pathfind around walls and through doorways.
- **`PlayerPrefs`:** Lightweight key-value storage used by `GameSettings` for Volume, Sensitivity, and Fullscreen.
