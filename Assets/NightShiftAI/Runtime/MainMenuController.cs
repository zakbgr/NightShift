using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Controls the Main Menu scene: Play, Settings (Volume, Sensitivity, Fullscreen), and Quit.
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainPanel;
    public GameObject settingsPanel;

    [Header("Settings Controls")]
    public Slider volumeSlider;
    public Text volumeValueText;
    public Slider sensitivitySlider;
    public Text sensitivityValueText;
    public Toggle fullscreenToggle;

    [Header("Scene")]
    public string gameSceneName = "NightShift_Hospital";

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        GameSettings.ApplyAll();

        if (mainPanel != null) mainPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        SyncSettingsUI();
    }

    public void OnPlayClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void OnSettingsClicked()
    {
        SyncSettingsUI();
        if (mainPanel != null) mainPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void OnBackFromSettingsClicked()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (mainPanel != null) mainPanel.SetActive(true);
    }

    public void OnQuitClicked()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void OnVolumeChanged(float value)
    {
        GameSettings.MasterVolume = value;
        if (volumeValueText != null)
            volumeValueText.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    public void OnSensitivityChanged(float value)
    {
        GameSettings.MouseSensitivity = value;
        if (sensitivityValueText != null)
            sensitivityValueText.text = value.ToString("0.0") + "x";
    }

    public void OnFullscreenChanged(bool isFullscreen)
    {
        GameSettings.IsFullscreen = isFullscreen;
    }

    private void SyncSettingsUI()
    {
        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
            if (volumeValueText != null)
                volumeValueText.text = Mathf.RoundToInt(GameSettings.MasterVolume * 100f) + "%";
        }

        if (sensitivitySlider != null)
        {
            sensitivitySlider.SetValueWithoutNotify(GameSettings.MouseSensitivity);
            if (sensitivityValueText != null)
                sensitivityValueText.text = GameSettings.MouseSensitivity.ToString("0.0") + "x";
        }

        if (fullscreenToggle != null)
            fullscreenToggle.SetIsOnWithoutNotify(GameSettings.IsFullscreen);
    }
}
