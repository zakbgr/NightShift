using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Central game state, objective progression, Spirit Seal HUD, jumpscare sequence,
/// pause menu, and end-game screens.
/// </summary>
public class NightShiftGameManager : MonoBehaviour
{
    public static NightShiftGameManager Instance { get; private set; }

    [Header("Objectives")]
    public int requiredFiles = 3;
    public int collectedFiles = 0;

    [Header("Game State")]
    public bool gameEnded;
    public bool playerWon;
    public bool isPaused;
    public string statusMessage = "Find the 3 patient files and reach the EXIT.";

    [Header("Scene References")]
    public SimpleFPSController playerController;
    public PlayerInteractor playerInteractor;
    public SpiritSeal playerSeal;
    public HorrorEventManager horrorEvents;
    public string mainMenuSceneName = "MainMenu";

    [Header("HUD UI")]
    public GameObject hudPanel;
    public Text filesCounterText;
    public Text statusText;
    public Text flashlightText;
    public Text spiritSealText;
    public Text interactionPromptText;
    public Image crosshairImage;
    public Image flashOverlayImage;

    [Header("Pause UI")]
    public GameObject pausePanel;
    public Slider pauseVolumeSlider;
    public Slider pauseSensitivitySlider;

    [Header("End Game UI")]
    public GameObject endPanel;
    public Text endTitleText;
    public Text endSubtitleText;

    private float elapsedSeconds;
    private float temporaryMsgTimer;
    private string baseObjectiveMessage;

    private float flashTimer;
    private float flashDuration;
    private Color flashStartColor;

    private bool jumpscareActive;
    private float jumpscareTimer;
    private Transform jumpscareTarget;

    private CanvasGroup endCanvasGroup;

    public bool IsGameplayBlocked => gameEnded || isPaused || jumpscareActive;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        GameSettings.ApplyAll();
        Time.timeScale = 1f;
        SetCursorLocked(true);

        baseObjectiveMessage = statusMessage;
        if (hudPanel != null) hudPanel.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (endPanel != null)
        {
            endCanvasGroup = endPanel.GetComponent<CanvasGroup>();
            endPanel.SetActive(false);
        }
        if (flashOverlayImage != null)
            flashOverlayImage.color = new Color(1f, 1f, 1f, 0f);
    }

    private void Start()
    {
        SyncPauseSliders();
        RefreshHUD();
    }

    private void Update()
    {
        UpdateScreenFlash();
        UpdateJumpscare();
        UpdateEndPanelFade();

        if (!gameEnded && !jumpscareActive && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            TogglePause();

        if (!IsGameplayBlocked)
        {
            elapsedSeconds += Time.deltaTime;
            if (temporaryMsgTimer > 0f)
            {
                temporaryMsgTimer -= Time.deltaTime;
                if (temporaryMsgTimer <= 0f)
                    statusMessage = baseObjectiveMessage;
            }
        }

        RefreshHUD();
    }

    public void CollectFile(string fileTitle, string fileDescription = "")
    {
        if (gameEnded) return;
        collectedFiles = Mathf.Min(collectedFiles + 1, requiredFiles);

        baseObjectiveMessage = collectedFiles >= requiredFiles
            ? "All files collected! Reach the Emergency EXIT."
            : $"Collected {fileTitle}. Find the remaining {requiredFiles - collectedFiles} file(s).";

        string displayMsg = string.IsNullOrEmpty(fileDescription)
            ? baseObjectiveMessage
            : $"{fileTitle}: \"{fileDescription}\"";

        ShowTemporaryMessage(displayMsg, 5.2f);

        if (horrorEvents != null)
            horrorEvents.OnFileCollected(collectedFiles, requiredFiles);

        RefreshHUD();
    }

    public bool CanEscape() => collectedFiles >= requiredFiles;

    public void ShowTemporaryMessage(string msg, float duration = 3.5f)
    {
        statusMessage = msg;
        temporaryMsgTimer = duration;
    }

    public void TriggerScreenFlash(Color color, float duration)
    {
        if (flashOverlayImage == null) return;
        flashStartColor = color;
        flashDuration = Mathf.Max(0.05f, duration);
        flashTimer = flashDuration;
        flashOverlayImage.color = color;
    }

    public void TriggerJumpscare(Transform ghostTransform, AudioClip jumpscareClip)
    {
        if (gameEnded || jumpscareActive) return;
        jumpscareActive = true;
        jumpscareTimer = 0.72f;
        jumpscareTarget = ghostTransform;

        if (jumpscareClip != null && playerController != null)
            AudioSource.PlayClipAtPoint(jumpscareClip, playerController.transform.position, 1f);

        TriggerScreenFlash(new Color(0.75f, 0.04f, 0.04f, 0.65f), 0.72f);
    }

    public void TogglePause()
    {
        if (gameEnded || jumpscareActive) return;
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        SetCursorLocked(!isPaused);

        if (pausePanel != null) pausePanel.SetActive(isPaused);
        if (isPaused) SyncPauseSliders();
    }

    public void EndGame(bool won)
    {
        if (gameEnded) return;
        gameEnded = true;
        jumpscareActive = false;
        isPaused = false;
        playerWon = won;
        Time.timeScale = 0f;
        SetCursorLocked(false);

        if (hudPanel != null) hudPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (endPanel != null)
        {
            endPanel.SetActive(true);
            if (endCanvasGroup != null) endCanvasGroup.alpha = 0f;
        }

        if (endTitleText != null)
        {
            endTitleText.text = won ? "YOU ESCAPED" : "GAME OVER";
            endTitleText.color = won ? new Color(0.45f, 0.92f, 0.55f) : new Color(0.92f, 0.22f, 0.22f);
        }

        if (endSubtitleText != null)
        {
            int mins = Mathf.FloorToInt(elapsedSeconds / 60f);
            int secs = Mathf.FloorToInt(elapsedSeconds % 60f);
            if (won)
            {
                string sealNote = playerSeal != null && playerSeal.HasSeal
                    ? $"Spirit Seal charges left: {playerSeal.ChargesRemaining}/{playerSeal.maxCharges}"
                    : "Survived without the Spirit Seal";
                endSubtitleText.text = $"Escaped in {mins:00}:{secs:00}  •  Files: {collectedFiles}/{requiredFiles}  •  {sealNote}";
            }
            else
            {
                endSubtitleText.text = $"The hospital claimed another night shift worker. (Files found: {collectedFiles}/{requiredFiles})";
            }
        }
    }

    public void OnRestartClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnMainMenuClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void OnPauseVolumeChanged(float value) => GameSettings.MasterVolume = value;
    public void OnPauseSensitivityChanged(float value) => GameSettings.MouseSensitivity = value;

    private void UpdateScreenFlash()
    {
        if (flashOverlayImage == null || flashTimer <= 0f) return;
        flashTimer -= Time.unscaledDeltaTime;
        float alpha = Mathf.Clamp01(flashTimer / flashDuration) * flashStartColor.a;
        flashOverlayImage.color = new Color(flashStartColor.r, flashStartColor.g, flashStartColor.b, alpha);
    }

    private void UpdateJumpscare()
    {
        if (!jumpscareActive) return;

        if (jumpscareTarget != null && playerController != null && playerController.cameraPivot != null)
        {
            Vector3 lookPos = jumpscareTarget.position + Vector3.up * 1.65f;
            Quaternion targetRot = Quaternion.LookRotation((lookPos - playerController.cameraPivot.position).normalized);
            playerController.cameraPivot.rotation = Quaternion.Slerp(
                playerController.cameraPivot.rotation, targetRot, Time.unscaledDeltaTime * 14f);
        }

        jumpscareTimer -= Time.unscaledDeltaTime;
        if (jumpscareTimer <= 0f)
            EndGame(false);
    }

    private void UpdateEndPanelFade()
    {
        if (!gameEnded || endCanvasGroup == null) return;
        endCanvasGroup.alpha = Mathf.MoveTowards(endCanvasGroup.alpha, 1f, Time.unscaledDeltaTime * 2.5f);
    }

    private void SyncPauseSliders()
    {
        if (pauseVolumeSlider != null)
            pauseVolumeSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
        if (pauseSensitivitySlider != null)
            pauseSensitivitySlider.SetValueWithoutNotify(GameSettings.MouseSensitivity);
    }

    private void RefreshHUD()
    {
        if (filesCounterText != null)
            filesCounterText.text = $"PATIENT FILES: {collectedFiles} / {requiredFiles}";

        if (statusText != null)
            statusText.text = statusMessage;

        if (flashlightText != null && playerController != null)
            flashlightText.text = playerController.IsFlashlightOn ? "FLASHLIGHT: ON  [F]" : "FLASHLIGHT: OFF  [F]";

        if (spiritSealText != null)
        {
            if (playerSeal == null || !playerSeal.HasSeal)
            {
                spiritSealText.text = "SPIRIT SEAL: Not Found";
                spiritSealText.color = new Color(0.58f, 0.62f, 0.68f);
            }
            else if (playerSeal.ChargesRemaining > 0)
            {
                spiritSealText.text = $"SPIRIT SEAL: {playerSeal.ChargesRemaining} / {playerSeal.maxCharges}  [Q]";
                spiritSealText.color = new Color(0.50f, 0.92f, 1.0f);
            }
            else
            {
                spiritSealText.text = "SPIRIT SEAL: Depleted";
                spiritSealText.color = new Color(0.75f, 0.35f, 0.35f);
            }
        }

        if (interactionPromptText != null && playerInteractor != null)
        {
            bool hasTarget = playerInteractor.HasTarget && !IsGameplayBlocked;
            interactionPromptText.gameObject.SetActive(hasTarget);
            if (hasTarget)
                interactionPromptText.text = playerInteractor.CurrentPrompt;
        }

        if (crosshairImage != null && playerInteractor != null)
        {
            crosshairImage.color = playerInteractor.HasTarget
                ? new Color(1f, 0.85f, 0.45f, 0.95f)
                : new Color(0.9f, 0.9f, 0.9f, 0.55f);
        }
    }

    private static void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
