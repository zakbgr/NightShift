using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Keeps the ghost hidden at the start of the shift, then awakens it after a delay
/// or when triggered early by a scripted horror event.
/// </summary>
public class GhostWake : MonoBehaviour
{
    public float delaySeconds = 12f;
    public AudioClip wakeWhisperClip;

    private float timer;
    private bool activated;
    private Renderer[] renderers;
    private Light[] lights;
    private GhostAI ghostAI;
    private Collider ghostCollider;
    private NavMeshAgent agent;

    public bool IsActivated => activated;

    private void Start()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        lights = GetComponentsInChildren<Light>(true);
        ghostAI = GetComponent<GhostAI>();
        ghostCollider = GetComponent<Collider>();
        agent = GetComponent<NavMeshAgent>();

        SetGhostActive(false);
    }

    private void Update()
    {
        if (activated) return;
        if (NightShiftGameManager.Instance != null && NightShiftGameManager.Instance.IsGameplayBlocked) return;

        timer += Time.deltaTime;
        if (timer >= delaySeconds)
            WakeNow();
    }

    public void WakeNow()
    {
        if (activated || (ghostAI != null && ghostAI.IsDefeated)) return;
        activated = true;
        SetGhostActive(true);

        if (wakeWhisperClip != null)
            AudioSource.PlayClipAtPoint(wakeWhisperClip, transform.position, 0.7f);
    }

    private void SetGhostActive(bool active)
    {
        if (renderers != null)
        {
            foreach (Renderer r in renderers)
            {
                if (r != null) r.enabled = active;
            }
        }
        if (lights != null)
        {
            foreach (Light l in lights)
            {
                if (l != null) l.enabled = active;
            }
        }
        if (ghostAI != null) ghostAI.enabled = active;
        if (ghostCollider != null) ghostCollider.enabled = active;
        if (agent != null) agent.enabled = active;
    }
}
