#if UNITY_EDITOR
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Builds clean uGUI canvases for the Main Menu and In-Game HUD/Pause/End screens.
/// </summary>
public static class NightShiftUIBuilder
{
    private static Font DefaultFont => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    public static void BuildMainMenuUI(MainMenuController controller)
    {
        EnsureEventSystem();
        Canvas canvas = CreateCanvas("MainMenuCanvas");

        // Dark horror backdrop
        CreatePanel("Background", canvas.transform, new Color(0.025f, 0.03f, 0.045f, 1f));

        // Main Panel
        GameObject mainPanel = CreatePanel("MainPanel", canvas.transform, new Color(0f, 0f, 0f, 0f));
        controller.mainPanel = mainPanel;

        CreateText("Title", mainPanel.transform, "THE NIGHT SHIFT", 68, FontStyle.Bold,
            new Color(0.90f, 0.92f, 0.95f), new Vector2(0, 195), new Vector2(960, 90), TextAnchor.MiddleCenter);
        CreateText("Subtitle", mainPanel.transform, "ABANDONED HOSPITAL  •  PSYCHOLOGICAL HORROR", 20, FontStyle.Normal,
            new Color(0.55f, 0.65f, 0.72f), new Vector2(0, 132), new Vector2(760, 40), TextAnchor.MiddleCenter);

        Button playBtn = CreateButton("PlayButton", mainPanel.transform, "PLAY", new Vector2(0, 28), new Vector2(310, 56));
        Button settingsBtn = CreateButton("SettingsButton", mainPanel.transform, "SETTINGS", new Vector2(0, -44), new Vector2(310, 56));
        Button quitBtn = CreateButton("QuitButton", mainPanel.transform, "QUIT", new Vector2(0, -116), new Vector2(310, 56));

        UnityEventTools.AddPersistentListener(playBtn.onClick, controller.OnPlayClicked);
        UnityEventTools.AddPersistentListener(settingsBtn.onClick, controller.OnSettingsClicked);
        UnityEventTools.AddPersistentListener(quitBtn.onClick, controller.OnQuitClicked);

        CreateText("ControlsHint", mainPanel.transform,
            "WASD: Move   |   SHIFT: Run   |   F: Flashlight   |   E: Interact   |   Q: Spirit Seal   |   ESC: Pause",
            17, FontStyle.Normal, new Color(0.52f, 0.57f, 0.62f),
            new Vector2(0, -245), new Vector2(1040, 40), TextAnchor.MiddleCenter);

        // Settings Panel
        GameObject settingsPanel = CreatePanel("SettingsPanel", canvas.transform, new Color(0.04f, 0.05f, 0.07f, 0.96f));
        controller.settingsPanel = settingsPanel;

        CreateText("SettingsTitle", settingsPanel.transform, "SETTINGS", 44, FontStyle.Bold,
            new Color(0.92f, 0.92f, 0.94f), new Vector2(0, 185), new Vector2(500, 60), TextAnchor.MiddleCenter);

        CreateText("VolumeLabel", settingsPanel.transform, "Master Volume", 22, FontStyle.Normal,
            Color.white, new Vector2(-130, 80), new Vector2(220, 40), TextAnchor.MiddleLeft);
        Slider volSlider = CreateSlider("VolumeSlider", settingsPanel.transform, new Vector2(80, 80), 0f, 1f, 0.85f);
        Text volVal = CreateText("VolumeValue", settingsPanel.transform, "85%", 20, FontStyle.Normal,
            Color.white, new Vector2(250, 80), new Vector2(80, 40), TextAnchor.MiddleLeft);
        controller.volumeSlider = volSlider;
        controller.volumeValueText = volVal;
        UnityEventTools.AddPersistentListener(volSlider.onValueChanged, controller.OnVolumeChanged);

        CreateText("SensLabel", settingsPanel.transform, "Mouse Sensitivity", 22, FontStyle.Normal,
            Color.white, new Vector2(-130, 15), new Vector2(220, 40), TextAnchor.MiddleLeft);
        Slider sensSlider = CreateSlider("SensitivitySlider", settingsPanel.transform, new Vector2(80, 15), 0.25f, 3.0f, 1.0f);
        Text sensVal = CreateText("SensValue", settingsPanel.transform, "1.0x", 20, FontStyle.Normal,
            Color.white, new Vector2(250, 15), new Vector2(80, 40), TextAnchor.MiddleLeft);
        controller.sensitivitySlider = sensSlider;
        controller.sensitivityValueText = sensVal;
        UnityEventTools.AddPersistentListener(sensSlider.onValueChanged, controller.OnSensitivityChanged);

        Toggle fsToggle = CreateToggle("FullscreenToggle", settingsPanel.transform, "Fullscreen", new Vector2(0, -55));
        controller.fullscreenToggle = fsToggle;
        UnityEventTools.AddPersistentListener(fsToggle.onValueChanged, controller.OnFullscreenChanged);

        Button backBtn = CreateButton("BackButton", settingsPanel.transform, "BACK", new Vector2(0, -145), new Vector2(240, 52));
        UnityEventTools.AddPersistentListener(backBtn.onClick, controller.OnBackFromSettingsClicked);

        settingsPanel.SetActive(false);
    }

    public static void BuildGameHUD(NightShiftGameManager gm)
    {
        EnsureEventSystem();
        Canvas canvas = CreateCanvas("GameUICanvas");

        // Screen Flash Overlay (Spirit Seal / Jumpscare)
        GameObject flashObj = CreatePanel("FlashOverlay", canvas.transform, new Color(1f, 1f, 1f, 0f));
        Image flashImg = flashObj.AddComponent<Image>();
        flashImg.color = new Color(1f, 1f, 1f, 0f);
        flashImg.raycastTarget = false;
        gm.flashOverlayImage = flashImg;

        // HUD Panel
        GameObject hudPanel = CreatePanel("HUDPanel", canvas.transform, new Color(0f, 0f, 0f, 0f));
        gm.hudPanel = hudPanel;

        Text filesText = CreateTopLeftText("FilesCounter", hudPanel.transform, "PATIENT FILES: 0 / 3", 24, FontStyle.Bold,
            new Color(0.95f, 0.92f, 0.85f), new Vector2(28, -24), new Vector2(460, 36));
        Text statusText = CreateTopLeftText("StatusText", hudPanel.transform, "Find the 3 patient files and reach the EXIT.", 19, FontStyle.Normal,
            new Color(0.75f, 0.82f, 0.88f), new Vector2(28, -62), new Vector2(960, 52));
        Text flashText = CreateTopLeftText("FlashlightStatus", hudPanel.transform, "FLASHLIGHT: ON  [F]", 18, FontStyle.Normal,
            new Color(0.86f, 0.86f, 0.65f), new Vector2(28, -118), new Vector2(360, 30));
        Text sealText = CreateTopLeftText("SpiritSealStatus", hudPanel.transform, "SPIRIT SEAL: Not Found", 18, FontStyle.Bold,
            new Color(0.58f, 0.62f, 0.68f), new Vector2(28, -148), new Vector2(360, 30));

        gm.filesCounterText = filesText;
        gm.statusText = statusText;
        gm.flashlightText = flashText;
        gm.spiritSealText = sealText;

        // Crosshair
        GameObject chObj = new GameObject("Crosshair");
        chObj.transform.SetParent(hudPanel.transform, false);
        Image chImg = chObj.AddComponent<Image>();
        chImg.color = new Color(0.9f, 0.9f, 0.9f, 0.55f);
        chImg.raycastTarget = false;
        RectTransform chRect = chObj.GetComponent<RectTransform>();
        chRect.anchoredPosition = Vector2.zero;
        chRect.sizeDelta = new Vector2(6, 6);
        gm.crosshairImage = chImg;

        // Interaction Prompt
        Text promptText = CreateText("InteractionPrompt", hudPanel.transform, "[E] Interact", 22, FontStyle.Bold,
            new Color(1f, 0.88f, 0.55f), new Vector2(0, -120), new Vector2(680, 42), TextAnchor.MiddleCenter);
        promptText.gameObject.SetActive(false);
        gm.interactionPromptText = promptText;

        // Pause Panel
        GameObject pausePanel = CreatePanel("PausePanel", canvas.transform, new Color(0.02f, 0.025f, 0.035f, 0.90f));
        gm.pausePanel = pausePanel;

        CreateText("PauseTitle", pausePanel.transform, "PAUSED", 44, FontStyle.Bold,
            Color.white, new Vector2(0, 175), new Vector2(400, 60), TextAnchor.MiddleCenter);

        CreateText("PauseVolLabel", pausePanel.transform, "Volume", 20, FontStyle.Normal,
            Color.white, new Vector2(-120, 95), new Vector2(180, 36), TextAnchor.MiddleLeft);
        Slider pVol = CreateSlider("PauseVolumeSlider", pausePanel.transform, new Vector2(70, 95), 0f, 1f, 0.85f);
        gm.pauseVolumeSlider = pVol;
        UnityEventTools.AddPersistentListener(pVol.onValueChanged, gm.OnPauseVolumeChanged);

        CreateText("PauseSensLabel", pausePanel.transform, "Sensitivity", 20, FontStyle.Normal,
            Color.white, new Vector2(-120, 40), new Vector2(180, 36), TextAnchor.MiddleLeft);
        Slider pSens = CreateSlider("PauseSensitivitySlider", pausePanel.transform, new Vector2(70, 40), 0.25f, 3.0f, 1.0f);
        gm.pauseSensitivitySlider = pSens;
        UnityEventTools.AddPersistentListener(pSens.onValueChanged, gm.OnPauseSensitivityChanged);

        Button resumeBtn = CreateButton("ResumeButton", pausePanel.transform, "RESUME", new Vector2(0, -35), new Vector2(280, 50));
        Button pRestartBtn = CreateButton("PauseRestartButton", pausePanel.transform, "RESTART", new Vector2(0, -98), new Vector2(280, 50));
        Button pMenuBtn = CreateButton("PauseMenuButton", pausePanel.transform, "MAIN MENU", new Vector2(0, -161), new Vector2(280, 50));

        UnityEventTools.AddPersistentListener(resumeBtn.onClick, gm.TogglePause);
        UnityEventTools.AddPersistentListener(pRestartBtn.onClick, gm.OnRestartClicked);
        UnityEventTools.AddPersistentListener(pMenuBtn.onClick, gm.OnMainMenuClicked);
        pausePanel.SetActive(false);

        // End Game Panel (Game Over / Victory)
        GameObject endPanel = CreatePanel("EndGamePanel", canvas.transform, new Color(0.02f, 0.02f, 0.03f, 0.94f));
        endPanel.AddComponent<CanvasGroup>();
        gm.endPanel = endPanel;

        Text endTitle = CreateText("EndTitle", endPanel.transform, "GAME OVER", 58, FontStyle.Bold,
            new Color(0.92f, 0.22f, 0.22f), new Vector2(0, 125), new Vector2(740, 80), TextAnchor.MiddleCenter);
        Text endSub = CreateText("EndSubtitle", endPanel.transform, "The hospital claimed another night shift worker.", 21, FontStyle.Normal,
            new Color(0.82f, 0.84f, 0.88f), new Vector2(0, 48), new Vector2(880, 50), TextAnchor.MiddleCenter);
        gm.endTitleText = endTitle;
        gm.endSubtitleText = endSub;

        Button restartBtn = CreateButton("RestartButton", endPanel.transform, "RESTART", new Vector2(0, -45), new Vector2(280, 54));
        Button menuBtn = CreateButton("MainMenuButton", endPanel.transform, "MAIN MENU", new Vector2(0, -112), new Vector2(280, 54));
        UnityEventTools.AddPersistentListener(restartBtn.onClick, gm.OnRestartClicked);
        UnityEventTools.AddPersistentListener(menuBtn.onClick, gm.OnMainMenuClicked);
        endPanel.SetActive(false);
    }

    private static void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null) return;
        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<InputSystemUIInputModule>();
    }

    private static Canvas CreateCanvas(string name)
    {
        GameObject obj = new GameObject(name);
        Canvas canvas = obj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = obj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        obj.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private static GameObject CreatePanel(string name, Transform parent, Color color)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        if (color.a > 0.001f)
        {
            Image img = obj.AddComponent<Image>();
            img.color = color;
        }
        return obj;
    }

    private static Text CreateText(string name, Transform parent, string content, int size, FontStyle style,
        Color color, Vector2 pos, Vector2 dims, TextAnchor align)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = dims;
        Text txt = obj.AddComponent<Text>();
        txt.font = DefaultFont;
        txt.text = content;
        txt.fontSize = size;
        txt.fontStyle = style;
        txt.color = color;
        txt.alignment = align;
        txt.raycastTarget = false;
        return txt;
    }

    private static Text CreateTopLeftText(string name, Transform parent, string content, int size, FontStyle style,
        Color color, Vector2 pos, Vector2 dims)
    {
        Text txt = CreateText(name, parent, content, size, style, color, pos, dims, TextAnchor.UpperLeft);
        RectTransform rt = txt.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = pos;
        return txt;
    }

    private static Button CreateButton(string name, Transform parent, string label, Vector2 pos, Vector2 size)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = obj.AddComponent<Image>();
        img.color = new Color(0.14f, 0.16f, 0.20f, 0.95f);

        Button btn = obj.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = new Color(0.14f, 0.16f, 0.20f, 1f);
        cb.highlightedColor = new Color(0.28f, 0.34f, 0.42f, 1f);
        cb.pressedColor = new Color(0.08f, 0.10f, 0.12f, 1f);
        btn.colors = cb;

        CreateText("Label", obj.transform, label, 22, FontStyle.Bold,
            new Color(0.92f, 0.94f, 0.96f), Vector2.zero, size, TextAnchor.MiddleCenter);
        return btn;
    }

    private static Slider CreateSlider(string name, Transform parent, Vector2 pos, float min, float max, float val)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(220, 26);

        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(obj.transform, false);
        RectTransform bgRt = bg.AddComponent<RectTransform>();
        bgRt.anchorMin = new Vector2(0, 0.25f);
        bgRt.anchorMax = new Vector2(1, 0.75f);
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        bg.AddComponent<Image>().color = new Color(0.22f, 0.24f, 0.28f, 1f);

        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(obj.transform, false);
        RectTransform faRt = fillArea.AddComponent<RectTransform>();
        faRt.anchorMin = new Vector2(0, 0.25f);
        faRt.anchorMax = new Vector2(1, 0.75f);
        faRt.offsetMin = Vector2.zero;
        faRt.offsetMax = Vector2.zero;

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform fRt = fill.AddComponent<RectTransform>();
        fRt.sizeDelta = Vector2.zero;
        fill.AddComponent<Image>().color = new Color(0.55f, 0.72f, 0.78f, 1f);

        GameObject handleArea = new GameObject("Handle Slide Area");
        handleArea.transform.SetParent(obj.transform, false);
        RectTransform haRt = handleArea.AddComponent<RectTransform>();
        haRt.anchorMin = Vector2.zero;
        haRt.anchorMax = Vector2.one;
        haRt.offsetMin = Vector2.zero;
        haRt.offsetMax = Vector2.zero;

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);
        RectTransform hRt = handle.AddComponent<RectTransform>();
        hRt.sizeDelta = new Vector2(20, 26);
        Image hImg = handle.AddComponent<Image>();
        hImg.color = Color.white;

        Slider slider = obj.AddComponent<Slider>();
        slider.minValue = min;
        slider.maxValue = max;
        slider.value = val;
        slider.fillRect = fRt;
        slider.handleRect = hRt;
        slider.targetGraphic = hImg;
        return slider;
    }

    private static Toggle CreateToggle(string name, Transform parent, string label, Vector2 pos)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(240, 34);

        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(obj.transform, false);
        RectTransform bgRt = bg.AddComponent<RectTransform>();
        bgRt.anchoredPosition = new Vector2(-95, 0);
        bgRt.sizeDelta = new Vector2(26, 26);
        Image bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.22f, 0.24f, 0.28f, 1f);

        GameObject check = new GameObject("Checkmark");
        check.transform.SetParent(bg.transform, false);
        RectTransform cRt = check.AddComponent<RectTransform>();
        cRt.anchoredPosition = Vector2.zero;
        cRt.sizeDelta = new Vector2(16, 16);
        Image cImg = check.AddComponent<Image>();
        cImg.color = new Color(0.55f, 0.78f, 0.85f, 1f);

        CreateText("Label", obj.transform, label, 22, FontStyle.Normal,
            Color.white, new Vector2(20, 0), new Vector2(180, 34), TextAnchor.MiddleLeft);

        Toggle toggle = obj.AddComponent<Toggle>();
        toggle.targetGraphic = bgImg;
        toggle.graphic = cImg;
        toggle.isOn = true;
        return toggle;
    }
}
#endif
