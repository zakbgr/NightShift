using UnityEngine;

/// <summary>
/// Hospital emergency exit door. Unlocks once all required patient files are collected.
/// </summary>
public class HospitalExit : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip lockedClip;
    public AudioClip unlockClip;
    public Light statusLight;

    private bool unlockedVisualApplied;

    private void Start()
    {
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        UpdateStatusLight(false);
    }

    public void UnlockExit()
    {
        if (unlockedVisualApplied) return;
        unlockedVisualApplied = true;
        UpdateStatusLight(true);
        if (audioSource != null && unlockClip != null)
            audioSource.PlayOneShot(unlockClip, 0.9f);
    }

    public void TryEscape()
    {
        if (NightShiftGameManager.Instance == null) return;

        if (NightShiftGameManager.Instance.CanEscape())
        {
            if (audioSource != null && unlockClip != null)
                audioSource.PlayOneShot(unlockClip, 0.9f);
            NightShiftGameManager.Instance.EndGame(true);
        }
        else
        {
            if (audioSource != null && lockedClip != null)
                audioSource.PlayOneShot(lockedClip, 0.8f);

            int remaining = NightShiftGameManager.Instance.requiredFiles - NightShiftGameManager.Instance.collectedFiles;
            NightShiftGameManager.Instance.ShowTemporaryMessage(
                $"Exit locked! Collect {remaining} more patient file(s).");
        }
    }

    private void UpdateStatusLight(bool unlocked)
    {
        if (statusLight == null) return;
        statusLight.color = unlocked ? new Color(0.15f, 0.95f, 0.35f) : new Color(0.95f, 0.15f, 0.15f);
    }
}
