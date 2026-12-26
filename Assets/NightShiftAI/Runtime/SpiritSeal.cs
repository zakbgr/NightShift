using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Supernatural player defence mechanic: once picked up, pressing [Q] unleashes a
/// Spirit Seal flash that stuns and temporarily banishes the ghost if within range.
/// </summary>
public class SpiritSeal : MonoBehaviour
{
    [Header("Settings")]
    public int maxCharges = 3;
    public float stunRange = 12f;
    public float stunDuration = 2.2f;
    public float banishDuration = 12f;
    public float cooldownSeconds = 0.25f;

    [Header("References")]
    public GhostAI ghostAI;
    public Light sealBurstLight;
    public AudioSource audioSource;
    public AudioClip sealClip;

    public bool HasSeal { get; private set; }
    public int ChargesRemaining { get; private set; }

    private float burstTimer;
    private float cooldownTimer;

    private void Awake()
    {
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (sealBurstLight != null) sealBurstLight.enabled = false;
    }

    public void GrantSeal()
    {
        HasSeal = true;
        ChargesRemaining = maxCharges;
    }

    private void Update()
    {
        if (burstTimer > 0f)
        {
            burstTimer -= Time.deltaTime;
            if (sealBurstLight != null)
            {
                sealBurstLight.intensity = Mathf.Lerp(0f, 8f, burstTimer / 0.35f);
                if (burstTimer <= 0f) sealBurstLight.enabled = false;
            }
        }

        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        if (NightShiftGameManager.Instance != null && NightShiftGameManager.Instance.IsGameplayBlocked)
            return;

        if (HasSeal && ChargesRemaining > 0 && cooldownTimer <= 0f &&
            Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
        {
            ActivateSeal();
        }
    }

    private void ActivateSeal()
    {
        ChargesRemaining--;
        cooldownTimer = cooldownSeconds;

        if (audioSource != null && sealClip != null)
        {
            audioSource.pitch = Random.Range(0.95f, 1.05f);
            audioSource.PlayOneShot(sealClip, 0.95f);
        }

        if (sealBurstLight != null)
        {
            sealBurstLight.enabled = true;
            sealBurstLight.intensity = 8f;
            burstTimer = 0.35f;
        }

        if (NightShiftGameManager.Instance != null)
            NightShiftGameManager.Instance.TriggerScreenFlash(new Color(0.55f, 0.92f, 1f, 0.45f), 0.35f);

        int banishedCount = 0;
        GhostAI[] allGhosts = FindObjectsByType<GhostAI>(FindObjectsSortMode.None);
        foreach (GhostAI ghost in allGhosts)
        {
            if (ghost == null || !ghost.IsCurrentlyActiveAndVisible) continue;
            float dist = Vector3.Distance(transform.position, ghost.transform.position);
            if (dist <= stunRange)
            {
                ghost.StunAndBanish(stunDuration, banishDuration);
                banishedCount++;
            }
        }

        if (NightShiftGameManager.Instance != null)
        {
            string msg = banishedCount > 0
                ? $"Spirit Seal banished {banishedCount} ghost(s)! ({ChargesRemaining} left)"
                : $"Spirit Seal flashed — no spirit nearby. ({ChargesRemaining} left)";
            NightShiftGameManager.Instance.ShowTemporaryMessage(msg, 3.2f);
        }
    }
}
