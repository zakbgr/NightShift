using UnityEngine;

/// <summary>
/// Triggers atmospheric horror events based on player progression and random timers:
/// flickering light surges, strange door movements, distant footsteps, corridor stalks,
/// behind-player apparitions, and emergency lighting.
/// </summary>
public class HorrorEventManager : MonoBehaviour
{
    [Header("Scene References")]
    public LightFlicker[] corridorLights;
    public SimpleDoor[] hospitalDoors;
    public GhostAI ghostAI;
    public GhostWake ghostWake;
    public HospitalExit hospitalExit;
    public Transform[] scriptedGhostSpawns;

    [Header("Audio")]
    public AudioSource stingerSource;
    public AudioClip horrorStingClip;
    public AudioClip ghostWhisperClip;
    public AudioClip distantFootstepsClip;

    private float ambientTimer = 20f;
    private int lastSoundIndex = -1;

    private void Update()
    {
        if (NightShiftGameManager.Instance != null && NightShiftGameManager.Instance.IsGameplayBlocked)
            return;

        ambientTimer -= Time.deltaTime;
        if (ambientTimer <= 0f)
        {
            ambientTimer = Random.Range(20f, 34f);
            PlayVariedAmbientEvent();
        }
    }

    public void OnFileCollected(int totalCollected, int requiredFiles)
    {
        if (totalCollected == 1)
        {
            SurgeAllLights(2.5f);
            PlayStinger(distantFootstepsClip != null ? distantFootstepsClip : horrorStingClip, 0.75f);

            if (ghostAI != null && !ghostAI.IsDefeated && scriptedGhostSpawns != null && scriptedGhostSpawns.Length > 1)
            {
                if (ghostWake != null) ghostWake.WakeNow();
                // Ghost stalks at far end of corridor, vanishing if approached
                ghostAI.ForceAppearAt(scriptedGhostSpawns[1].position, false, true);
            }
        }
        else if (totalCollected == 2)
        {
            SurgeAllLights(3.2f);
            PlayStinger(ghostWhisperClip, 0.85f);

            if (hospitalDoors != null && hospitalDoors.Length > 0)
            {
                SimpleDoor door = hospitalDoors[Random.Range(0, hospitalDoors.Length)];
                if (door != null) door.SetOpen(!door.IsOpen, true);
            }

            // Brief apparition behind the player
            if (ghostAI != null && !ghostAI.IsDefeated)
            {
                if (ghostWake != null) ghostWake.WakeNow();
                ghostAI.AppearBehindPlayer(4.2f);
            }
        }
        else if (totalCollected >= requiredFiles)
        {
            if (hospitalExit != null) hospitalExit.UnlockExit();
            SurgeAllLights(4.5f);
            SetEmergencyLighting(new Color(0.85f, 0.18f, 0.18f));
            PlayStinger(horrorStingClip, 0.95f);

            if (ghostAI != null && !ghostAI.IsDefeated && scriptedGhostSpawns != null && scriptedGhostSpawns.Length > 0)
            {
                if (ghostWake != null) ghostWake.WakeNow();
                ghostAI.ForceAppearAt(scriptedGhostSpawns[0].position, true, false);
            }
        }
    }

    private void PlayVariedAmbientEvent()
    {
        AudioClip[] pool = { horrorStingClip, ghostWhisperClip, distantFootstepsClip };
        int idx = Random.Range(0, pool.Length);
        if (idx == lastSoundIndex) idx = (idx + 1) % pool.Length;
        lastSoundIndex = idx;

        PlayStinger(pool[idx], 0.42f);
        SurgeAllLights(1.2f);
    }

    private void SurgeAllLights(float duration)
    {
        if (corridorLights == null) return;
        foreach (LightFlicker lf in corridorLights)
        {
            if (lf != null) lf.TriggerSurge(duration);
        }
    }

    private void SetEmergencyLighting(Color tint)
    {
        if (corridorLights == null) return;
        foreach (LightFlicker lf in corridorLights)
        {
            if (lf != null) lf.SetEmergencyTint(tint);
        }
    }

    private void PlayStinger(AudioClip clip, float volume)
    {
        if (stingerSource != null && clip != null)
        {
            stingerSource.pitch = Random.Range(0.94f, 1.06f);
            stingerSource.PlayOneShot(clip, volume);
        }
    }
}
