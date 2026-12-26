#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// Automatically builds the complete Night Shift AI horror game:
/// procedural textures, procedural audio, URP materials, horror post-processing,
/// Main Menu scene, Hospital gameplay scene with NavMesh, Ghost AI, Spirit Seal,
/// horror events, and Windows build tools.
/// </summary>
public static class NightShiftAutoBuilder
{
    private const string Root = "Assets/NightShiftAI";
    private const string SceneFolder = Root + "/Scenes";
    private const string MainMenuScenePath = SceneFolder + "/MainMenu.unity";
    private const string HospitalScenePath = SceneFolder + "/NightShift_Hospital.unity";
    private const string HorrorProfilePath = Root + "/HorrorVolumeProfile.asset";

    [MenuItem("Night Shift AI/Build Complete Horror Game")]
    public static void BuildAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        EnsureFolder(Root);
        EnsureFolder(SceneFolder);

        NightShiftAudioGenerator.GenerateAll();
        NightShiftTextureGenerator.GenerateAll();

        BuildMainMenuScene();
        BuildHospitalScene();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MainMenuScenePath, true),
            new EditorBuildSettingsScene(HospitalScenePath, true)
        };

        ValidateProject();

        Debug.Log("Night Shift AI: Complete polished horror game built (MainMenu + NightShift_Hospital).");
        EditorUtility.DisplayDialog(
            "Night Shift AI",
            "Complete polished horror game created!\n\n" +
            "Scenes added to Build Settings:\n" +
            "1. MainMenu\n" +
            "2. NightShift_Hospital\n\n" +
            "Open MainMenu or NightShift_Hospital and press Play.",
            "OK");
    }

    [MenuItem("Night Shift AI/Validate Project & Scenes")]
    public static void ValidateProject()
    {
        bool urpActive = GraphicsSettings.currentRenderPipeline != null;
        Debug.Log($"[Validate] Active Render Pipeline: {(urpActive ? GraphicsSettings.currentRenderPipeline.name : "Built-in")}");

        int issues = 0;
        if (!File.Exists(MainMenuScenePath)) { Debug.LogWarning("[Validate] Missing MainMenu.unity"); issues++; }
        if (!File.Exists(HospitalScenePath)) { Debug.LogWarning("[Validate] Missing NightShift_Hospital.unity"); issues++; }
        if (EditorBuildSettings.scenes.Length < 2)
        {
            Debug.LogWarning("[Validate] Build Settings should include MainMenu and NightShift_Hospital.");
            issues++;
        }

        if (issues == 0)
            Debug.Log("[Validate] Project validation passed with 0 missing scene/build issues.");
        else
            Debug.LogWarning($"[Validate] Completed with {issues} warning(s). Run 'Build Complete Horror Game' to regenerate.");
    }

    [MenuItem("Night Shift AI/Build Windows (.exe)")]
    public static void BuildWindowsExecutable()
    {
        if (!File.Exists(MainMenuScenePath) || !File.Exists(HospitalScenePath))
            BuildAll();

        string buildDir = "Builds/Windows";
        Directory.CreateDirectory(buildDir);
        string exePath = Path.Combine(buildDir, "NightShift.exe");

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { MainMenuScenePath, HospitalScenePath },
            locationPathName = exePath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.Log($"Night Shift AI: Windows build succeeded at {exePath} ({report.summary.totalSize / (1024 * 1024)} MB)");
            EditorUtility.DisplayDialog("Build Succeeded", $"Windows build created at:\n{exePath}", "OK");
        }
        else
        {
            Debug.LogError($"Night Shift AI: Windows build failed ({report.summary.result}).");
        }
    }

    private static void BuildMainMenuScene()
    {
        Scene menuScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.02f, 0.025f, 0.035f);
        camObj.AddComponent<AudioListener>();

        AudioSource ambient = camObj.AddComponent<AudioSource>();
        ambient.clip = NightShiftAudioGenerator.LoadClip("ambient_hospital.wav");
        ambient.loop = true;
        ambient.volume = 0.45f;
        ambient.playOnAwake = true;

        GameObject menuObj = new GameObject("MainMenuController");
        MainMenuController controller = menuObj.AddComponent<MainMenuController>();
        NightShiftUIBuilder.BuildMainMenuUI(controller);

        EditorSceneManager.SaveScene(menuScene, MainMenuScenePath);
    }

    private static void BuildHospitalScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        RenderSettings.ambientLight = new Color(0.055f, 0.065f, 0.085f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.022f, 0.028f, 0.042f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.042f;

        // Dedicated URP Horror Post-Processing Volume
        VolumeProfile profile = GetOrCreateHorrorVolumeProfile();
        if (profile != null)
        {
            GameObject volObj = new GameObject("Global Horror Volume");
            Volume vol = volObj.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;
        }

        // Materials
        Material floorMat = MakeMat("Hospital_Floor", new Color(0.75f, 0.78f, 0.80f), "tex_floor_tiles.png", 0.35f, new Vector2(6, 14));
        Material ceilingMat = MakeMat("Hospital_Ceiling", new Color(0.70f, 0.72f, 0.74f), "tex_ceiling_tile.png", 0.12f, new Vector2(6, 14));
        Material wallMat = MakeMat("Hospital_Walls", new Color(0.82f, 0.85f, 0.82f), "tex_wall_plaster.png", 0.10f, new Vector2(4, 2));
        Material darkMetalMat = MakeMat("Dark_Metal", new Color(0.42f, 0.45f, 0.50f), "tex_metal_dark.png", 0.55f, Vector2.one);
        Material woodDoorMat = MakeMat("Hospital_Door", new Color(0.75f, 0.65f, 0.58f), "tex_wood_door.png", 0.25f, Vector2.one);
        Material bedSheetMat = MakeMat("Bed_Sheet", new Color(0.85f, 0.85f, 0.82f), "tex_bed_sheet.png", 0.08f, Vector2.one);
        Material blanketMat = MakeMat("Bed_Blanket", new Color(0.24f, 0.32f, 0.36f), "tex_bed_sheet.png", 0.08f, Vector2.one);
        Material bloodMat = MakeMat("Blood_Stain", new Color(0.85f, 0.85f, 0.85f), "tex_blood_stain.png", 0.65f, Vector2.one);
        Material windowMat = MakeMat("Dirty_Window", new Color(0.65f, 0.75f, 0.90f), "tex_dirty_window.png", 0.85f, Vector2.one, true, new Color(0.05f, 0.08f, 0.14f));
        Material ghostMat = MakeMat("Ghost_Pale", new Color(0.58f, 0.78f, 0.84f), null, 0.1f, Vector2.one, true, new Color(0.22f, 0.42f, 0.48f));
        Material ghostEyeMat = MakeMat("Ghost_Eyes", new Color(0.85f, 0.98f, 1f), null, 0.9f, Vector2.one, true, new Color(1.6f, 2.4f, 2.8f));
        Material fileMat = MakeMat("Patient_File", Color.white, "tex_patient_file.png", 0.15f, Vector2.one, true, new Color(0.22f, 0.16f, 0.10f));
        Material sealMat = MakeMat("Spirit_Seal", Color.white, "tex_spirit_seal.png", 0.4f, Vector2.one, true, new Color(0.35f, 0.85f, 1.0f));
        Material exitGreenMat = MakeMat("Exit_Green", new Color(0.1f, 0.85f, 0.35f), null, 0.2f, Vector2.one, true, new Color(0.2f, 1.6f, 0.5f));
        Material lampStripMat = MakeMat("Lamp_Strip", new Color(0.88f, 0.94f, 1f), null, 0.2f, Vector2.one, true, new Color(0.65f, 0.78f, 0.88f));

        GameObject envRoot = new GameObject("Hospital_Environment");

        // Main Corridor & Reception Shell
        CreateBox("Main Floor", new Vector3(0, -0.15f, 8), new Vector3(12, 0.3f, 34), floorMat, envRoot.transform);
        CreateBox("Ceiling", new Vector3(0, 3.35f, 8), new Vector3(12, 0.25f, 34), ceilingMat, envRoot.transform);
        CreateBox("Back Wall", new Vector3(0, 1.6f, -9), new Vector3(12, 3.2f, 0.3f), wallMat, envRoot.transform);
        CreateBox("End Wall Left", new Vector3(-3.55f, 1.6f, 25), new Vector3(4.9f, 3.2f, 0.3f), wallMat, envRoot.transform);
        CreateBox("End Wall Right", new Vector3(3.55f, 1.6f, 25), new Vector3(4.9f, 3.2f, 0.3f), wallMat, envRoot.transform);
        CreateBox("End Wall Lintel", new Vector3(0, 2.95f, 25), new Vector3(2.2f, 0.5f, 0.3f), wallMat, envRoot.transform);

        // Outer Corridor Walls & Baseboards
        CreateBox("Left Outer Wall", new Vector3(-6, 1.6f, 8), new Vector3(0.3f, 3.2f, 34), wallMat, envRoot.transform);
        CreateBox("Right Outer Wall", new Vector3(6, 1.6f, 8), new Vector3(0.3f, 3.2f, 34), wallMat, envRoot.transform);
        CreateBox("Left Baseboard", new Vector3(-5.82f, 0.1f, 8), new Vector3(0.06f, 0.2f, 34), darkMetalMat, envRoot.transform);
        CreateBox("Right Baseboard", new Vector3(5.82f, 0.1f, 8), new Vector3(0.06f, 0.2f, 34), darkMetalMat, envRoot.transform);

        // Reception Area Details + Inspectable Memo
        CreateBox("Reception Desk", new Vector3(-1.4f, 0.55f, -5.8f), new Vector3(3.6f, 1.1f, 1.0f), darkMetalMat, envRoot.transform);
        CreateBox("Desk Counter Top", new Vector3(-1.4f, 1.12f, -5.8f), new Vector3(3.7f, 0.06f, 1.1f), woodDoorMat, envRoot.transform);
        CreateBox("Desk Monitor", new Vector3(-1.2f, 1.42f, -5.7f), new Vector3(0.75f, 0.52f, 0.08f), ghostMat, envRoot.transform);
        CreateBox("Waiting Bench", new Vector3(3.6f, 0.35f, -6.5f), new Vector3(2.4f, 0.5f, 0.7f), woodDoorMat, envRoot.transform);
        CreateBox("Reception Window", new Vector3(5.82f, 1.7f, -5.5f), new Vector3(0.08f, 1.4f, 2.4f), windowMat, envRoot.transform);

        GameObject memoObj = CreateBox("Night Shift Memo", new Vector3(-0.2f, 1.18f, -5.55f), new Vector3(0.36f, 0.03f, 0.48f), bedSheetMat, envRoot.transform);
        InspectableNote memo = memoObj.AddComponent<InspectableNote>();
        memo.noteTitle = "Night Shift Memo";
        memo.noteText = "All staff evacuated. Recover the 3 patient files. A Spirit Seal was left in Room 102 — press [Q] if it gets close.";
        memo.readClip = NightShiftAudioGenerator.LoadClip("paper_pickup.wav");

        // Corridor Details (beams, gurney, wheelchair prop, crates, blood stains)
        for (int z = -2; z <= 22; z += 6)
        {
            CreateBox("Ceiling Beam " + z, new Vector3(0, 3.12f, z), new Vector3(5.8f, 0.2f, 0.28f), darkMetalMat, envRoot.transform);
        }
        CreateBox("Abandoned Gurney", new Vector3(2.0f, 0.45f, 14.2f), new Vector3(0.95f, 0.75f, 2.0f), darkMetalMat, envRoot.transform);
        CreateBox("Gurney Sheet", new Vector3(2.0f, 0.86f, 14.2f), new Vector3(0.85f, 0.08f, 1.85f), bedSheetMat, envRoot.transform);
        CreateBox("Blood Stain Corridor", new Vector3(1.1f, 0.01f, 13.8f), new Vector3(1.3f, 0.01f, 1.4f), bloodMat, envRoot.transform);
        CreateBox("Blood Stain Room 102", new Vector3(2.4f, 0.01f, 9.2f), new Vector3(1.1f, 0.01f, 1.1f), bloodMat, envRoot.transform);
        CreateBox("Supply Crate A", new Vector3(-2.1f, 0.4f, 6.2f), new Vector3(0.8f, 0.8f, 0.8f), woodDoorMat, envRoot.transform);
        CreateBox("Supply Crate B", new Vector3(2.1f, 0.35f, 20.5f), new Vector3(0.7f, 0.7f, 0.9f), woodDoorMat, envRoot.transform);

        // Build 3 Patient Rooms with Doorways & Hinged Doors
        List<SimpleDoor> doors = new List<SimpleDoor>();
        AudioClip doorClip = NightShiftAudioGenerator.LoadClip("door_creak.wav");

        doors.Add(BuildPatientRoom("Patient Room 101", -4.3f, 2f, wallMat, floorMat, darkMetalMat, woodDoorMat, bedSheetMat, blanketMat, windowMat, doorClip, false, envRoot.transform));
        doors.Add(BuildPatientRoom("Patient Room 102", 4.3f, 10f, wallMat, floorMat, darkMetalMat, woodDoorMat, bedSheetMat, blanketMat, windowMat, doorClip, true, envRoot.transform));
        doors.Add(BuildPatientRoom("Patient Room 103", -4.3f, 18f, wallMat, floorMat, darkMetalMat, woodDoorMat, bedSheetMat, blanketMat, windowMat, doorClip, false, envRoot.transform));

        // Flickering Corridor Lights + Fixtures + Subtle Electric Buzz
        List<LightFlicker> flickers = new List<LightFlicker>();
        AudioClip buzzClip = NightShiftAudioGenerator.LoadClip("electric_buzz.wav");
        for (int i = 0; i < 4; i++)
        {
            Vector3 lampPos = new Vector3(0, 3.16f, -3f + i * 7.5f);
            CreateBox("Fluorescent Housing " + (i + 1), lampPos + new Vector3(0, 0.04f, 0), new Vector3(1.2f, 0.08f, 0.28f), darkMetalMat, envRoot.transform);
            CreateBox("Fluorescent Tube " + (i + 1), lampPos - new Vector3(0, 0.02f, 0), new Vector3(1.05f, 0.04f, 0.16f), lampStripMat, envRoot.transform);

            GameObject lamp = new GameObject("Flickering Fluorescent " + (i + 1));
            lamp.transform.SetParent(envRoot.transform);
            lamp.transform.position = lampPos - new Vector3(0, 0.18f, 0);
            Light light = lamp.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 10f;
            light.intensity = 1.85f;
            light.color = new Color(0.82f, 0.90f, 0.96f);
            flickers.Add(lamp.AddComponent<LightFlicker>());

            if (i % 2 == 1 && buzzClip != null)
            {
                AudioSource buzz = lamp.AddComponent<AudioSource>();
                buzz.clip = buzzClip;
                buzz.loop = true;
                buzz.spatialBlend = 1f;
                buzz.maxDistance = 8f;
                buzz.volume = 0.16f;
                buzz.playOnAwake = true;
            }
        }

        // Bake NavMesh on Hospital Environment
        NavMeshSurface navSurface = envRoot.AddComponent<NavMeshSurface>();
        navSurface.collectObjects = CollectObjects.Children;
        navSurface.BuildNavMesh();

        // Patient Files (3 Collectibles with narrative descriptions)
        AudioClip paperClip = NightShiftAudioGenerator.LoadClip("paper_pickup.wav");
        CreateFile("Patient File #101", "Patient heard footsteps outside Ward A at 03:00 before vanishing.", new Vector3(-4.2f, 1.02f, 0.9f), fileMat, paperClip);
        CreateFile("Patient File #102", "Dr. Vance left the Spirit Seal in Room 102 to repel the entity.", new Vector3(4.2f, 1.02f, 8.9f), fileMat, paperClip);
        CreateFile("Patient File #103", "Emergency exit override unlocked. Do not let it corner you.", new Vector3(-4.2f, 1.02f, 16.9f), fileMat, paperClip);

        // Spirit Seal Pickup in Room 102
        GameObject sealPickupObj = CreateBox("Spirit Seal Talisman", new Vector3(4.2f, 0.96f, 11.4f), new Vector3(0.36f, 0.06f, 0.36f), sealMat);
        SpiritSealPickup sealPickup = sealPickupObj.AddComponent<SpiritSealPickup>();
        sealPickup.pickupClip = NightShiftAudioGenerator.LoadClip("spirit_seal.wav");
        GameObject sealLightObj = new GameObject("Spirit Seal Glow");
        sealLightObj.transform.SetParent(sealPickupObj.transform, false);
        Light sealLight = sealLightObj.AddComponent<Light>();
        sealLight.type = LightType.Point;
        sealLight.range = 3.2f;
        sealLight.intensity = 1.4f;
        sealLight.color = new Color(0.45f, 0.92f, 1f);

        // Emergency Exit
        GameObject exitDoor = CreateBox("Emergency Exit Door", new Vector3(0, 1.35f, 24.85f), new Vector3(2.2f, 2.7f, 0.22f), darkMetalMat);
        HospitalExit exitComp = exitDoor.AddComponent<HospitalExit>();
        AudioSource exitAudio = exitDoor.AddComponent<AudioSource>();
        exitAudio.spatialBlend = 1f;
        exitComp.audioSource = exitAudio;
        exitComp.lockedClip = NightShiftAudioGenerator.LoadClip("exit_locked.wav");
        exitComp.unlockClip = NightShiftAudioGenerator.LoadClip("exit_unlock.wav");

        GameObject exitLightObj = new GameObject("Exit Status Light");
        exitLightObj.transform.position = new Vector3(0, 2.75f, 24.4f);
        Light exitLight = exitLightObj.AddComponent<Light>();
        exitLight.type = LightType.Point;
        exitLight.range = 5.5f;
        exitLight.intensity = 2.0f;
        exitComp.statusLight = exitLight;

        CreateBox("EXIT Sign", new Vector3(0, 2.95f, 24.7f), new Vector3(1.5f, 0.35f, 0.08f), exitGreenMat);

        // Player
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0, 0.1f, -3.5f);
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.32f;
        cc.center = new Vector3(0, 0.9f, 0);

        AudioSource playerAudio = player.AddComponent<AudioSource>();
        playerAudio.spatialBlend = 0f;

        SimpleFPSController fps = player.AddComponent<SimpleFPSController>();
        fps.audioSource = playerAudio;
        fps.footstepClip = NightShiftAudioGenerator.LoadClip("footstep.wav");
        fps.flashlightClickClip = NightShiftAudioGenerator.LoadClip("flashlight_click.wav");

        GameObject cameraObj = new GameObject("Player Camera");
        cameraObj.tag = "MainCamera";
        cameraObj.transform.SetParent(player.transform);
        cameraObj.transform.localPosition = new Vector3(0, 1.6f, 0);
        Camera cam = cameraObj.AddComponent<Camera>();
        cam.fieldOfView = 72f;
        cam.nearClipPlane = 0.1f;
        cameraObj.AddComponent<AudioListener>();
        fps.cameraPivot = cameraObj.transform;

        GameObject flashlightObj = new GameObject("Flashlight");
        flashlightObj.transform.SetParent(cameraObj.transform);
        flashlightObj.transform.localPosition = new Vector3(0.18f, -0.12f, 0.25f);
        Light flashlight = flashlightObj.AddComponent<Light>();
        flashlight.type = LightType.Spot;
        flashlight.range = 20f;
        flashlight.spotAngle = 56f;
        flashlight.intensity = 4.5f;
        flashlight.shadows = LightShadows.Soft;
        fps.flashlight = flashlight;

        // Spirit Seal Burst Light on Camera
        GameObject burstLightObj = new GameObject("SpiritSealBurstLight");
        burstLightObj.transform.SetParent(cameraObj.transform, false);
        Light burstLight = burstLightObj.AddComponent<Light>();
        burstLight.type = LightType.Point;
        burstLight.range = 14f;
        burstLight.color = new Color(0.50f, 0.92f, 1f);
        burstLight.enabled = false;

        SpiritSeal playerSeal = player.AddComponent<SpiritSeal>();
        playerSeal.sealBurstLight = burstLight;
        playerSeal.audioSource = playerAudio;
        playerSeal.sealClip = NightShiftAudioGenerator.LoadClip("spirit_seal.wav");

        PlayerInteractor interactor = player.AddComponent<PlayerInteractor>();
        interactor.playerCamera = cam;

        // Ghost & Patrol Waypoints
        Transform[] patrolPoints = new Transform[]
        {
            CreateWaypoint("Ghost Patrol 1 (Corridor South)", new Vector3(0, 0.1f, 3f)),
            CreateWaypoint("Ghost Patrol 2 (Corridor Mid)", new Vector3(0, 0.1f, 11f)),
            CreateWaypoint("Ghost Patrol 3 (Room 102 Door)", new Vector3(1.8f, 0.1f, 10f)),
            CreateWaypoint("Ghost Patrol 4 (Corridor North)", new Vector3(0, 0.1f, 19f)),
            CreateWaypoint("Ghost Patrol 5 (Room 103 Door)", new Vector3(-1.8f, 0.1f, 18f))
        };

        GameObject ghost = new GameObject("Hospital Ghost");
        ghost.transform.position = new Vector3(0, 0.1f, 19f);
        CapsuleCollider ghostCol = ghost.AddComponent<CapsuleCollider>();
        ghostCol.isTrigger = true;
        ghostCol.height = 1.9f;
        ghostCol.radius = 0.35f;
        ghostCol.center = new Vector3(0, 0.95f, 0);

        NavMeshAgent agent = ghost.AddComponent<NavMeshAgent>();
        agent.speed = 1.65f;
        agent.radius = 0.35f;
        agent.height = 1.8f;
        agent.acceleration = 12f;
        agent.angularSpeed = 360f;

        // Upgraded Ghost Visuals (draped figure, reaching arms, glowing eyes, eerie aura light)
        GameObject ghostVisual = new GameObject("GhostVisual");
        ghostVisual.transform.SetParent(ghost.transform);
        ghostVisual.transform.localPosition = Vector3.zero;
        CreatePrimitiveChild("LowerRobe", PrimitiveType.Cylinder, ghostVisual.transform, new Vector3(0, 0.60f, 0), new Vector3(0.50f, 0.58f, 0.48f), ghostMat);
        CreatePrimitiveChild("Torso", PrimitiveType.Capsule, ghostVisual.transform, new Vector3(0, 1.22f, 0), new Vector3(0.46f, 0.45f, 0.38f), ghostMat);
        CreatePrimitiveChild("Arm_L", PrimitiveType.Capsule, ghostVisual.transform, new Vector3(-0.30f, 1.28f, 0.18f), new Vector3(0.12f, 0.36f, 0.12f), ghostMat, new Vector3(42f, 0f, 12f));
        CreatePrimitiveChild("Arm_R", PrimitiveType.Capsule, ghostVisual.transform, new Vector3(0.30f, 1.28f, 0.18f), new Vector3(0.12f, 0.36f, 0.12f), ghostMat, new Vector3(42f, 0f, -12f));
        CreatePrimitiveChild("Head", PrimitiveType.Sphere, ghostVisual.transform, new Vector3(0, 1.84f, 0.02f), new Vector3(0.36f, 0.42f, 0.36f), ghostMat);
        CreatePrimitiveChild("Eye_L", PrimitiveType.Sphere, ghostVisual.transform, new Vector3(-0.08f, 1.88f, 0.17f), new Vector3(0.06f, 0.06f, 0.06f), ghostEyeMat);
        CreatePrimitiveChild("Eye_R", PrimitiveType.Sphere, ghostVisual.transform, new Vector3(0.08f, 1.88f, 0.17f), new Vector3(0.06f, 0.06f, 0.06f), ghostEyeMat);

        GameObject ghostLightObj = new GameObject("GhostAuraLight");
        ghostLightObj.transform.SetParent(ghostVisual.transform, false);
        ghostLightObj.transform.localPosition = new Vector3(0, 1.5f, 0.2f);
        Light ghostGlow = ghostLightObj.AddComponent<Light>();
        ghostGlow.type = LightType.Point;
        ghostGlow.range = 4.5f;
        ghostGlow.intensity = 1.1f;
        ghostGlow.color = new Color(0.55f, 0.90f, 1f);

        AudioSource ghostAudio = ghost.AddComponent<AudioSource>();
        ghostAudio.spatialBlend = 0.75f;
        ghostAudio.maxDistance = 18f;

        GhostAI ai = ghost.AddComponent<GhostAI>();
        ai.player = player.transform;
        ai.patrolPoints = patrolPoints;
        ai.visualRoot = ghostVisual.transform;
        ai.ghostGlowLight = ghostGlow;
        ai.audioSource = ghostAudio;
        ai.whisperClip = NightShiftAudioGenerator.LoadClip("ghost_whisper.wav");
        ai.breathingClip = NightShiftAudioGenerator.LoadClip("ghost_breathing.wav");
        ai.heartbeatClip = NightShiftAudioGenerator.LoadClip("heartbeat.wav");
        ai.jumpscareClip = NightShiftAudioGenerator.LoadClip("jumpscare.wav");
        ai.flashlightReactionClip = NightShiftAudioGenerator.LoadClip("ghost_whisper.wav");
        ai.defeatClip = NightShiftAudioGenerator.LoadClip("spirit_seal.wav");
        playerSeal.ghostAI = ai;

        GhostWake wake = ghost.AddComponent<GhostWake>();
        wake.delaySeconds = 12f;
        wake.wakeWhisperClip = ai.whisperClip;

        // Ambient Audio & Horror Event Manager
        GameObject horrorObj = new GameObject("Horror Event Manager");
        AudioSource ambientSource = horrorObj.AddComponent<AudioSource>();
        ambientSource.clip = NightShiftAudioGenerator.LoadClip("ambient_hospital.wav");
        ambientSource.loop = true;
        ambientSource.volume = 0.42f;
        ambientSource.playOnAwake = true;

        AudioSource stingerSource = horrorObj.AddComponent<AudioSource>();
        stingerSource.spatialBlend = 0f;

        HorrorEventManager horrorEvents = horrorObj.AddComponent<HorrorEventManager>();
        horrorEvents.corridorLights = flickers.ToArray();
        horrorEvents.hospitalDoors = doors.ToArray();
        horrorEvents.ghostAI = ai;
        horrorEvents.ghostWake = wake;
        horrorEvents.hospitalExit = exitComp;
        horrorEvents.scriptedGhostSpawns = new[] { patrolPoints[1], patrolPoints[3] };
        horrorEvents.stingerSource = stingerSource;
        horrorEvents.horrorStingClip = NightShiftAudioGenerator.LoadClip("horror_sting.wav");
        horrorEvents.ghostWhisperClip = ai.whisperClip;
        horrorEvents.distantFootstepsClip = NightShiftAudioGenerator.LoadClip("distant_footsteps.wav");

        // Moonlight
        GameObject sun = new GameObject("Moonlight");
        sun.transform.rotation = Quaternion.Euler(48f, -25f, 0f);
        Light directional = sun.AddComponent<Light>();
        directional.type = LightType.Directional;
        directional.intensity = 0.14f;
        directional.color = new Color(0.50f, 0.58f, 0.78f);

        // Game Manager & UI
        GameObject managerObj = new GameObject("Game Manager");
        NightShiftGameManager gm = managerObj.AddComponent<NightShiftGameManager>();
        gm.playerController = fps;
        gm.playerInteractor = interactor;
        gm.playerSeal = playerSeal;
        gm.horrorEvents = horrorEvents;
        NightShiftUIBuilder.BuildGameHUD(gm);

        EditorSceneManager.SaveScene(scene, HospitalScenePath);
        Selection.activeGameObject = player;
    }

    private static SimpleDoor BuildPatientRoom(string name, float x, float z, Material wall, Material floor,
        Material dark, Material doorMat, Material sheetMat, Material blanketMat, Material windowMat,
        AudioClip doorClip, bool startAjar, Transform parent)
    {
        GameObject roomRoot = new GameObject(name);
        roomRoot.transform.SetParent(parent);

        bool leftSide = x < 0f;
        float wallX = leftSide ? x + 1.6f : x - 1.6f;

        CreateBox(name + " Floor", new Vector3(x, 0f, z), new Vector3(3.2f, 0.15f, 5.2f), floor, roomRoot.transform);
        CreateBox(name + " Back Wall", new Vector3(x, 1.6f, z + 2.6f), new Vector3(3.2f, 3.2f, 0.2f), wall, roomRoot.transform);
        CreateBox(name + " Front Divider", new Vector3(x, 1.6f, z - 2.6f), new Vector3(3.2f, 3.2f, 0.2f), wall, roomRoot.transform);
        CreateBox(name + " Outer Window", new Vector3(x + (leftSide ? -1.52f : 1.52f), 1.75f, z + 0.5f), new Vector3(0.08f, 1.2f, 1.8f), windowMat, roomRoot.transform);

        // Corridor-facing wall with 1.3m doorway
        float doorZ = z - 0.8f;
        CreateBox(name + " Wall North", new Vector3(wallX, 1.6f, z + 1.225f), new Vector3(0.2f, 3.2f, 2.75f), wall, roomRoot.transform);
        CreateBox(name + " Wall South", new Vector3(wallX, 1.6f, z - 2.025f), new Vector3(0.2f, 3.2f, 1.15f), wall, roomRoot.transform);
        CreateBox(name + " Door Lintel", new Vector3(wallX, 2.75f, doorZ), new Vector3(0.2f, 0.9f, 1.3f), wall, roomRoot.transform);

        // Hinged Door Pivot
        GameObject hinge = new GameObject(name + " Door Hinge");
        hinge.transform.SetParent(roomRoot.transform);
        hinge.transform.position = new Vector3(wallX, 0f, doorZ - 0.62f);

        CreateBox(name + " Door", new Vector3(wallX, 1.15f, doorZ), new Vector3(0.1f, 2.28f, 1.22f), doorMat, hinge.transform);
        CreateBox("Door Handle", new Vector3(wallX + (leftSide ? 0.08f : -0.08f), 1.05f, doorZ + 0.45f), new Vector3(0.12f, 0.08f, 0.14f), dark, hinge.transform);

        SimpleDoor doorComp = hinge.AddComponent<SimpleDoor>();
        doorComp.openAngle = leftSide ? -92f : 92f;
        AudioSource doorAudio = hinge.AddComponent<AudioSource>();
        doorAudio.spatialBlend = 1f;
        doorComp.audioSource = doorAudio;
        doorComp.doorClip = doorClip;
        if (startAjar)
            hinge.transform.localRotation = Quaternion.Euler(0f, leftSide ? -28f : 28f, 0f);

        // Detailed Hospital Bed (frame, headboard, mattress, blanket, pillow)
        CreateBox(name + " Bed Frame", new Vector3(x, 0.35f, z + 0.9f), new Vector3(1.5f, 0.32f, 2.1f), dark, roomRoot.transform);
        CreateBox(name + " Headboard", new Vector3(x, 0.72f, z + 1.92f), new Vector3(1.5f, 0.75f, 0.08f), dark, roomRoot.transform);
        CreateBox(name + " Mattress", new Vector3(x, 0.58f, z + 0.9f), new Vector3(1.42f, 0.18f, 1.98f), sheetMat, roomRoot.transform);
        CreateBox(name + " Blanket", new Vector3(x, 0.68f, z + 0.55f), new Vector3(1.44f, 0.06f, 1.15f), blanketMat, roomRoot.transform);
        CreateBox(name + " Pillow", new Vector3(x, 0.73f, z + 1.58f), new Vector3(0.85f, 0.16f, 0.45f), sheetMat, roomRoot.transform);

        // IV Stand next to Bed
        float ivX = x + (leftSide ? 0.95f : -0.95f);
        CreateBox(name + " IV Base", new Vector3(ivX, 0.05f, z + 1.4f), new Vector3(0.45f, 0.06f, 0.45f), dark, roomRoot.transform);
        CreateBox(name + " IV Pole", new Vector3(ivX, 1.05f, z + 1.4f), new Vector3(0.04f, 2.0f, 0.04f), dark, roomRoot.transform);
        CreateBox(name + " IV Bag", new Vector3(ivX, 1.82f, z + 1.32f), new Vector3(0.14f, 0.24f, 0.08f), windowMat, roomRoot.transform);

        // Nightstand
        CreateBox(name + " Nightstand", new Vector3(x + (leftSide ? 0.1f : -0.1f), 0.45f, z - 1.1f), new Vector3(0.75f, 0.9f, 0.75f), dark, roomRoot.transform);

        // Subtle room light
        GameObject rLight = new GameObject(name + " Light");
        rLight.transform.SetParent(roomRoot.transform);
        rLight.transform.position = new Vector3(x, 2.75f, z);
        Light l = rLight.AddComponent<Light>();
        l.type = LightType.Point;
        l.range = 6.5f;
        l.intensity = 0.78f;
        l.color = new Color(0.72f, 0.80f, 0.88f);

        return doorComp;
    }

    private static VolumeProfile GetOrCreateHorrorVolumeProfile()
    {
        VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(HorrorProfilePath);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, HorrorProfilePath);
        }

        if (!profile.TryGet(out Vignette vignette))
            vignette = profile.Add<Vignette>(true);
        vignette.intensity.Override(0.36f);
        vignette.smoothness.Override(0.45f);

        if (!profile.TryGet(out Bloom bloom))
            bloom = profile.Add<Bloom>(true);
        bloom.threshold.Override(0.95f);
        bloom.intensity.Override(0.35f);

        if (!profile.TryGet(out FilmGrain grain))
            grain = profile.Add<FilmGrain>(true);
        grain.intensity.Override(0.24f);

        if (!profile.TryGet(out ColorAdjustments colorAdj))
            colorAdj = profile.Add<ColorAdjustments>(true);
        colorAdj.saturation.Override(-22f);
        colorAdj.postExposure.Override(-0.12f);

        EditorUtility.SetDirty(profile);
        AssetDatabase.SaveAssets();
        return profile;
    }

    private static void CreateFile(string title, string description, Vector3 pos, Material mat, AudioClip pickupClip)
    {
        GameObject file = CreateBox(title, pos, new Vector3(0.42f, 0.08f, 0.55f), mat);
        PatientFile pf = file.AddComponent<PatientFile>();
        pf.fileTitle = title;
        pf.fileDescription = description;
        pf.pickupClip = pickupClip;
    }

    private static Transform CreateWaypoint(string name, Vector3 pos)
    {
        GameObject wp = new GameObject(name);
        wp.transform.position = pos;
        return wp.transform;
    }

    private static GameObject CreateBox(string name, Vector3 pos, Vector3 scale, Material mat, Transform parent = null)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        if (parent != null) obj.transform.SetParent(parent, true);
        obj.transform.position = pos;
        obj.transform.localScale = scale;
        if (mat != null) obj.GetComponent<Renderer>().sharedMaterial = mat;
        return obj;
    }

    private static void CreatePrimitiveChild(string name, PrimitiveType type, Transform parent,
        Vector3 localPos, Vector3 localScale, Material mat, Vector3 localEuler = default)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = localPos;
        obj.transform.localScale = localScale;
        if (localEuler != default) obj.transform.localRotation = Quaternion.Euler(localEuler);
        Object.DestroyImmediate(obj.GetComponent<Collider>());
        if (mat != null) obj.GetComponent<Renderer>().sharedMaterial = mat;
    }

    private static Material MakeMat(string name, Color color, string textureFile, float smoothness, Vector2 tiling,
        bool emission = false, Color emissionColor = default)
    {
        string folder = Root + "/Materials";
        EnsureFolder(folder);
        string path = folder + "/" + name + ".mat";

        bool usingSRP = GraphicsSettings.currentRenderPipeline != null;
        Shader shader = usingSRP ? Shader.Find("Universal Render Pipeline/Lit") : Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Standard");

        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(shader);
            mat.name = name;
            AssetDatabase.CreateAsset(mat, path);
        }
        else
        {
            mat.shader = shader;
        }

        mat.SetColor("_BaseColor", color);
        mat.color = color;
        mat.SetFloat("_Smoothness", smoothness);

        if (!string.IsNullOrEmpty(textureFile))
        {
            Texture2D tex = NightShiftTextureGenerator.LoadTexture(textureFile);
            if (tex != null)
            {
                mat.SetTexture("_BaseMap", tex);
                mat.mainTexture = tex;
                mat.mainTextureScale = tiling;
            }
        }

        if (emission)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emissionColor == default ? color * 1.5f : emissionColor);
        }

        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string folder = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folder);
    }
}
#endif
