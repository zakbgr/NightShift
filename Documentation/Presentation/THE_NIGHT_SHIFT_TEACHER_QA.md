# THE NIGHT SHIFT — University Teacher Q&A Defence (42 Questions)

## 1. General Project Questions
1. **Why did you choose Unity for this project?**  
   Unity 6.3 LTS provides a complete 3D rendering pipeline (URP), built-in `CharacterController` physics, `NavMesh` AI navigation, uGUI, and cross-platform Windows builds in a single workflow suitable for a 3-student team.
2. **Why use C#?**  
   C# is Unity's primary scripting language, strongly typed, object-oriented, and supports clean `MonoBehaviour` component separation without external runtimes.
3. **Why build a horror game with Unity primitives instead of downloaded 3D models?**  
   Using primitives paired with procedural `.png` textures (`NightShiftTextureGenerator.cs`) and URP Lit materials keeps the project 100% offline, avoids third-party license/import issues, and lets us focus on gameplay systems and atmosphere.
4. **How long is a typical playthrough?**  
   About 5–10 minutes, matching a university live demonstration.

## 2. Game Design Questions
5. **Why set the game in a small abandoned hospital?**  
   A single main corridor with 3 side patient rooms creates tight sightlines, natural choke points, and clear spatial orientation without overwhelming players or inflating level-design scope.
6. **Why use first-person perspective?**  
   First-person (`SimpleFPSController`) limits peripheral vision, making the directional flashlight cone and behind-player ghost apparitions far more suspenseful.
7. **How does the player know what to do without a tutorial?**  
   The HUD displays `PATIENT FILES: 0 / 3` and status hints, the Reception Desk has an inspectable `Night Shift Memo` hinting at Room 102's Spirit Seal, and the crosshair highlights when aiming at interactables.
8. **Why have two defensive mechanics (Flashlight + Spirit Seal)?**  
   They offer distinct risk-reward choices: the **Spirit Seal (`Q`)** gives instant emergency breathing room (limited to 3 charges), while the **Flashlight (`F`)** permanently banishes the ghost but requires keeping aim for 3 seconds while the ghost keeps chasing.

## 3. Unity Architecture Questions
9. **How is the project organized?**  
   `Assets/NightShiftAI/` separates `Runtime/` scripts, `Editor/` automation tools, `Scenes/`, `Materials/`, `Textures/`, and `Audio/`.
10. **How do scripts communicate with each other?**  
    Through direct Inspector references (`NightShiftAutoBuilder` wires `Player`, `GhostAI`, `HorrorEventManager`, and `NightShiftGameManager`), `NightShiftGameManager.Instance` singleton access, and `GetComponentInParent<T>()` / `FindObjectsByType<GhostAI>()` lookups.
11. **Why use a Singleton in `NightShiftGameManager`?**  
    Multiple independent scripts (`PatientFile`, `HospitalExit`, `GhostAI`, `SpiritSeal`, `SimpleFPSController`) need to query `IsGameplayBlocked`, `CanEscape()`, or `CollectFile()` without coupling every prefab to a direct manager reference.
12. **What is the role of `NightShiftAutoBuilder.cs`?**  
    It is an Editor-only (`#if UNITY_EDITOR`) builder that generates audio, textures, URP materials, `HorrorVolumeProfile`, both scenes, `NavMeshSurface` baking, and Windows `.exe` builds reproducibly.

## 4. C# Programming Questions
13. **What is the difference between `Awake()` and `Start()` in your scripts?**  
    `Awake()` initializes self-references and singletons (`NightShiftGameManager.Instance`, `GetComponent<CharacterController>()`), while `Start()` runs after all `Awake()` calls to read cross-object references (`GhostAI.Start()` grabs `SimpleFPSController` from `player`).
14. **Why use `Time.deltaTime` and `Time.unscaledDeltaTime`?**  
    `Time.deltaTime` makes movement (`SimpleFPSController`), timers (`GhostWake`), and exposure (`GhostAI`) frame-rate independent. `Time.unscaledDeltaTime` lets `NightShiftGameManager` run the `0.72s` jumpscare and End Screen fade even when `Time.timeScale = 0f`.
15. **How do you prevent a script from throwing `NullReferenceException`?**  
    We null-check references (`if (player == null)`, `if (NightShiftGameManager.Instance != null)`, `if (Keyboard.current == null)`) before dereferencing them.
16. **Why are Editor scripts wrapped in `#if UNITY_EDITOR`?**  
    `UnityEditor` APIs (`AssetDatabase`, `EditorSceneManager`, `BuildPipeline`) do not exist in standalone Windows builds; `#if UNITY_EDITOR` excludes them from compilation during builds.

## 5. Player Movement & Input Questions
17. **Why did you use `UnityEngine.InputSystem` instead of `Input.GetAxis()`?**  
    `ProjectSettings.asset` has `activeInputHandler: 1` (New Input System only). Calling legacy `UnityEngine.Input` throws an `InvalidOperationException`, so `SimpleFPSController`, `PlayerInteractor`, `SpiritSeal`, and `NightShiftGameManager` use `Keyboard.current` and `Mouse.current`.
18. **Why `CharacterController` instead of `Rigidbody` for the player?**  
    `CharacterController` handles stair stepping, slope limits, and wall sliding cleanly without physics tipping or bouncy collisions.
19. **How is mouse look clamped?**  
    `pitch = Mathf.Clamp(pitch - delta.y * sens, -80f, 80f)` prevents the camera from flipping upside down, while yaw rotates the root `Player` transform around `Vector3.up`.
20. **How are footsteps synchronized with movement?**  
    `UpdateFootstepsAndBob()` checks `move.sqrMagnitude > 0.01f && controller.isGrounded` and counts down `stepTimer` (`0.52s` walking, `0.34s` running) before playing `footstep.wav` with slight random pitch.

## 6. Interaction & Raycasting Questions
21. **How does the player interact with objects?**  
    `PlayerInteractor` casts a `Physics.Raycast` `3.2m` forward from `playerCamera` every frame and checks `GetComponentInParent<T>()` for `SimpleDoor`, `PatientFile`, `SpiritSealPickup`, `InspectableNote`, and `HospitalExit`.
22. **Why `GetComponentInParent<T>()` instead of `GetComponent<T>()`?**  
    Compound objects like `SimpleDoor` have the collider on a child `Door` mesh while `SimpleDoor` sits on the `Door Hinge` parent pivot.
23. **Why does `PlayerInteractor` pass `QueryTriggerInteraction.Collide`?**  
    So trigger colliders on interactables can still be detected by the interaction raycast.
24. **How does `SimpleDoor` swing from its edge instead of its center?**  
    The door mesh is a child of a `Door Hinge` GameObject positioned at the door frame edge; `SimpleDoor` rotates the hinge's `localRotation` with `Quaternion.Slerp`.

## 7. Ghost AI Questions
25. **How does the ghost navigate around walls and through doorways?**  
    `NightShiftAutoBuilder` bakes a `NavMeshSurface` over `Hospital_Environment`, and `GhostAI` uses a `NavMeshAgent` (`SetDestination`), falling back to `Vector3.MoveTowards` only if no NavMesh is present.
26. **How does the ghost detect the player?**  
    Either visually via `HasLineOfSight()` (`Physics.Linecast` ignoring triggers) within `11m`, or by hearing a sprinting player (`playerController.IsRunning`) within `4.5m`.
27. **How does the ghost stop chasing?**  
    If the player gets `>= 17m` away or breaks line-of-sight for `5` consecutive seconds (`loseSightDuration`).
28. **Why doesn't the ghost attack immediately at the start of the game?**  
    `GhostWake` disables the ghost's renderers, lights, collider, `NavMeshAgent`, and `GhostAI` for `12` seconds (or until File 1 is collected) so the player can orient themselves first.
29. **What is a `StalkEncounter`?**  
    Triggered by `HorrorEventManager` (`ForceAppearAt(..., stalkOnly: true)` or `AppearBehindPlayer()`), the ghost stands watching the player and vanishes (`VanishFor(5.0f)`) if approached within `6m` or after `4.5s`.

## 8. Flashlight & Spirit Seal Questions
30. **How is the flashlight weakness implemented?**  
    `GhostAI.UpdateFlashlightExposure()` checks if `IsFlashlightOn` is true, distance `<= 12m`, angle `<= 30°`, and `Physics.Linecast` is unobstructed. Exposure accumulates (`Time.deltaTime`) toward `3.0s` to trigger `DefeatGhost()`, and decays at `0.75/s` if aimed away.
31. **How do you prevent the ghost from freezing when illuminated?**  
    `UpdateFlashlightExposure()` runs as a non-blocking damage/reaction check inside `Update()` without setting `chasing = false` or `agent.isStopped = true`, so the ghost keeps chasing while shaking and flickering.
32. **How do you prevent the ghost from being defeated instantly?**  
    The player must sustain aim for `flashlightDefeatDuration` (`3.0` continuous seconds), and moving the beam off the ghost decays progress (`0.75/s`).
33. **How are Spirit Seal charges managed and displayed?**  
    `SpiritSeal` stores `ChargesRemaining` (initialized to `maxCharges = 3` by `GrantSeal()`). `NightShiftGameManager.RefreshHUD()` reads `playerSeal.HasSeal` and `playerSeal.ChargesRemaining` to update `spiritSealText`.
34. **What happens if both the Flashlight and Spirit Seal are used on the ghost?**  
    If `SpiritSeal` stuns the ghost (`isStunned = true`), `HandleStunState()` runs before `UpdateFlashlightExposure()`, banning it for `12s` without conflict. Once `DefeatGhost()` runs, `isDefeated = true` permanently disables both systems for that ghost.

## 9. UI & Game Management Questions
35. **How are horror events triggered and prevented from repeating?**  
    `HorrorEventManager.OnFileCollected(totalCollected, requiredFiles)` fires once per collected file (`1`, `2`, `3`), and `PatientFile.Collect()` sets `collected = true` and destroys the file so it cannot be collected twice.
36. **How do you manage game states (Playing, Paused, Jumpscare, Victory, Game Over)?**  
    `NightShiftGameManager` tracks `isPaused`, `jumpscareActive`, `gameEnded`, and `playerWon`, exposing `IsGameplayBlocked` to freeze player/ghost updates and toggling `Time.timeScale` and `Cursor.lockState`.
37. **How are UI buttons wired in a code-generated scene?**  
    `NightShiftUIBuilder` uses `UnityEventTools.AddPersistentListener(...)` so button `onClick` and slider `onValueChanged` bindings are serialized into the `.unity` scene files.
38. **Why use `UnityEngine.UI.Text` with `LegacyRuntime.ttf` instead of TextMeshPro?**  
    It avoids requiring manual `TMP Essentials` asset import popups in fresh Unity projects, keeping automated scene building 100% self-contained.

## 10. Testing, Bugs, Limitations & Future Improvements
39. **How did you test the game?**  
    We performed full static code inspection across all C# scripts, verified `Builds/Windows/NightShift.exe` exists, and documented manual Play Mode test cases for the open Unity Editor (since `Temp/UnityLockfile` blocks CLI batchmode while the Editor is open).
40. **What are the current limitations?**  
    Unity primitive geometry (no rigged animations), a single hospital floor, no mid-game save system, and `Builds/Windows/NightShift.exe` needs a rebuild after the final `GhostAI.cs` update.
41. **Why is `NightShift.exe` needing a rebuild?**  
    `NightShift.exe` was built before the final edit to `GhostAI.cs` (which kept the ghost moving under the flashlight). Running `Night Shift AI > Build Windows (.exe)` updates the executable.
42. **What would you improve with more time?**  
    Add a subtle visual progress indicator when burning the ghost, replace primitive furniture/ghost meshes with rigged free 3D assets, add a second hospital wing, and add an automated Unity Test Framework PlayMode test suite.
