using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Supernatural hospital ghost AI with NavMesh patrol, sight/hearing chase,
/// stalk/behind-player encounters, Spirit Seal stun/banish, flashlight defeat, and jumpscare trigger.
/// </summary>
public class GhostAI : MonoBehaviour
{
    [Header("Targets & Patrol")]
    public Transform player;
    public Transform[] patrolPoints;
    public Transform visualRoot;
    public Light ghostGlowLight;

    [Header("Speeds & Ranges")]
    public float patrolSpeed = 1.65f;
    public float chaseSpeed = 3.15f;
    public float detectionRange = 11f;
    public float hearingRange = 4.5f;
    public float catchDistance = 1.35f;
    public float loseDistance = 17f;
    public float loseSightDuration = 5f;

    [Header("Flashlight Defence")]
    [Tooltip("Maximum distance at which the player's flashlight can affect the ghost.")]
    public float flashlightDetectionRange = 12f;
    [Tooltip("Half-angle (degrees) from the flashlight forward vector to count as a direct hit.")]
    public float flashlightBeamAngle = 30f;
    [Tooltip("Continuous seconds of flashlight exposure required to permanently defeat the ghost.")]
    public float flashlightDefeatDuration = 3.0f;
    [Tooltip("Rate per second at which exposure decays when the flashlight moves off the ghost.")]
    public float flashlightRecoverRate = 0.75f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip whisperClip;
    public AudioClip breathingClip;
    public AudioClip heartbeatClip;
    public AudioClip jumpscareClip;
    public AudioClip flashlightReactionClip;
    public AudioClip defeatClip;

    private NavMeshAgent agent;
    private SimpleFPSController playerController;
    private Renderer[] childRenderers;
    private Collider ghostCollider;
    private Vector3 visualBaseLocalPos;
    private float baseGlowIntensity = 1.1f;

    private int patrolIndex;
    private bool chasing;
    private bool isVanished;
    private bool isStunned;
    private bool isStalkEncounter;
    private bool isExposedToLight;
    private bool isDefeated;
    private bool jumpscareTriggered;

    private float timeSinceSeen;
    private float heartbeatTimer;
    private float breathingTimer = 4f;
    private float vanishTimer;
    private float reappearTimer;
    private float stunTimer;
    private float pendingBanishDuration;
    private float stalkTimer;
    private float flashlightExposure;
    private float reactionSoundCooldown;

    public bool IsDefeated => isDefeated;
    public bool IsCurrentlyActiveAndVisible => enabled && !isDefeated && !isVanished && !isStunned;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        ghostCollider = GetComponent<Collider>();
        childRenderers = GetComponentsInChildren<Renderer>(true);
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (visualRoot != null) visualBaseLocalPos = visualRoot.localPosition;
        if (ghostGlowLight != null) baseGlowIntensity = ghostGlowLight.intensity;
    }

    private void Start()
    {
        if (player != null)
            playerController = player.GetComponent<SimpleFPSController>();
    }

    public void ForceAppearAt(Vector3 position, bool aggressiveHunt, bool stalkOnly = false)
    {
        if (isDefeated) return;

        isVanished = false;
        isStunned = false;
        isExposedToLight = false;
        flashlightExposure = 0f;
        isStalkEncounter = stalkOnly;
        stalkTimer = stalkOnly ? 4.5f : 0f;
        reappearTimer = 0f;
        vanishTimer = 0f;
        SetVisualsVisible(true);
        if (ghostCollider != null) ghostCollider.enabled = !stalkOnly;

        WarpTo(position);

        if (aggressiveHunt)
        {
            chaseSpeed = Mathf.Max(chaseSpeed, 3.65f);
            detectionRange = Mathf.Max(detectionRange, 14f);
            chasing = true;
            timeSinceSeen = 0f;
        }
        else if (stalkOnly)
        {
            chasing = false;
            if (agent != null && agent.enabled && agent.isOnNavMesh)
                agent.ResetPath();
        }

        PlayOneShot(whisperClip, 0.85f);
    }

    public void AppearBehindPlayer(float distanceBehind = 4.2f)
    {
        if (isDefeated || player == null) return;
        Vector3 desired = player.position - player.forward * distanceBehind;
        if (NavMesh.SamplePosition(desired, out NavMeshHit hit, 2.5f, NavMesh.AllAreas))
            ForceAppearAt(hit.position, false, true);
        else
            ForceAppearAt(desired, false, true);
    }

    public void StunAndBanish(float stunDuration, float banishDuration)
    {
        if (isDefeated || isVanished || isStunned) return;
        isStunned = true;
        chasing = false;
        isStalkEncounter = false;
        isExposedToLight = false;
        stunTimer = stunDuration;
        pendingBanishDuration = banishDuration;
        if (ghostCollider != null) ghostCollider.enabled = false;
        if (agent != null && agent.enabled && agent.isOnNavMesh)
            agent.isStopped = true;
    }

    private void Update()
    {
        if (isDefeated || player == null || jumpscareTriggered) return;

        if (NightShiftGameManager.Instance != null && NightShiftGameManager.Instance.IsGameplayBlocked)
        {
            if (agent != null && agent.enabled && agent.isOnNavMesh)
                agent.isStopped = true;
            return;
        }

        if (HandleStunState()) return;
        if (HandleVanishCycle()) return;

        UpdateFloatingVisual();
        UpdateAtmosphericAudio();

        UpdateFlashlightExposure();
        if (isDefeated) return;

        if (isStalkEncounter)
        {
            HandleStalkEncounter();
            return;
        }

        if (agent != null && agent.enabled && agent.isOnNavMesh)
            agent.isStopped = false;

        float distance = Vector3.Distance(transform.position, player.position);
        bool canSee = HasLineOfSight() && distance <= detectionRange;
        bool canHear = playerController != null && playerController.IsRunning && distance <= hearingRange;

        if (canSee || canHear)
        {
            if (!chasing)
            {
                chasing = true;
                PlayOneShot(whisperClip, 0.85f);
            }
            timeSinceSeen = 0f;
        }
        else if (chasing)
        {
            timeSinceSeen += Time.deltaTime;
            if (distance >= loseDistance || timeSinceSeen >= loseSightDuration)
                chasing = false;
        }

        if (chasing)
        {
            MoveToward(player.position, chaseSpeed);
            vanishTimer = 0f;
        }
        else
        {
            Patrol();
        }

        if (distance <= catchDistance && NightShiftGameManager.Instance != null)
        {
            jumpscareTriggered = true;
            NightShiftGameManager.Instance.TriggerJumpscare(transform, jumpscareClip);
        }
    }

    private void UpdateFlashlightExposure()
    {
        if (reactionSoundCooldown > 0f)
            reactionSoundCooldown -= Time.deltaTime;

        isExposedToLight = IsIlluminatedByPlayerFlashlight();
        if (!isExposedToLight)
        {
            if (flashlightExposure > 0f)
                flashlightExposure = Mathf.Max(0f, flashlightExposure - flashlightRecoverRate * Time.deltaTime);

            if (ghostGlowLight != null)
                ghostGlowLight.intensity = baseGlowIntensity;
            SetVisualsVisible(true);
            return;
        }

        // Accumulate exposure while keeping movement and chase active.
        flashlightExposure += Time.deltaTime;
        float progress = Mathf.Clamp01(flashlightExposure / Mathf.Max(0.1f, flashlightDefeatDuration));

        // Visual shake, recoil tilt, and flicker proportional to weakening progress.
        if (visualRoot != null)
        {
            float shakeAmp = Mathf.Lerp(0.03f, 0.09f, progress);
            Vector3 shake = Random.insideUnitSphere * shakeAmp;
            visualRoot.localPosition += shake;
            visualRoot.localRotation = Quaternion.Euler(-10f * progress, 0f, Mathf.Sin(Time.time * 28f) * 8f);
        }

        if (ghostGlowLight != null)
        {
            float flicker = Random.value > 0.35f ? 1.8f : 0.25f;
            ghostGlowLight.intensity = baseGlowIntensity * flicker * (1f - progress * 0.5f);
        }

        // Subtle body flicker as the entity weakens (only while exposed).
        if (progress > 0.35f && childRenderers != null)
        {
            bool showMesh = Random.value > (0.25f * progress);
            foreach (Renderer r in childRenderers)
            {
                if (r != null) r.enabled = showMesh;
            }
        }

        if (reactionSoundCooldown <= 0f)
        {
            reactionSoundCooldown = 0.85f;
            AudioClip clip = flashlightReactionClip != null ? flashlightReactionClip : whisperClip;
            if (audioSource != null && clip != null)
            {
                audioSource.pitch = Mathf.Lerp(1.05f, 1.35f, progress);
                audioSource.PlayOneShot(clip, 0.8f);
            }
        }

        if (flashlightExposure >= flashlightDefeatDuration)
        {
            DefeatGhost();
        }
    }

    private bool IsIlluminatedByPlayerFlashlight()
    {
        if (playerController == null || !playerController.IsFlashlightOn)
            return false;

        Transform beamOrigin = playerController.FlashlightTransform;
        if (beamOrigin == null) return false;

        Vector3 ghostTarget = transform.position + Vector3.up * 1.15f;
        Vector3 toGhost = ghostTarget - beamOrigin.position;
        float dist = toGhost.magnitude;
        if (dist > flashlightDetectionRange || dist < 0.01f)
            return false;

        float angle = Vector3.Angle(beamOrigin.forward, toGhost.normalized);
        if (angle > flashlightBeamAngle)
            return false;

        if (Physics.Linecast(beamOrigin.position, ghostTarget, out RaycastHit hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            return hit.transform == transform || hit.transform.IsChildOf(transform) || hit.transform == player;
        }

        return true;
    }

    private void DefeatGhost()
    {
        if (isDefeated) return;
        isDefeated = true;
        isExposedToLight = false;
        chasing = false;
        isStalkEncounter = false;

        AudioClip clip = defeatClip != null ? defeatClip : (jumpscareClip != null ? jumpscareClip : whisperClip);
        if (clip != null)
            AudioSource.PlayClipAtPoint(clip, transform.position, 0.9f);

        SetVisualsVisible(false);
        if (ghostCollider != null) ghostCollider.enabled = false;
        if (agent != null && agent.enabled)
        {
            if (agent.isOnNavMesh) agent.ResetPath();
            agent.enabled = false;
        }

        if (NightShiftGameManager.Instance != null)
        {
            NightShiftGameManager.Instance.TriggerScreenFlash(new Color(0.85f, 0.95f, 1f, 0.35f), 0.35f);
            NightShiftGameManager.Instance.ShowTemporaryMessage("THE ENTITY HAS BEEN BANISHED", 5.0f);
        }

        enabled = false;
    }

    private bool HandleStunState()
    {
        if (!isStunned) return false;

        stunTimer -= Time.deltaTime;
        if (visualRoot != null)
            visualRoot.localPosition = visualBaseLocalPos + Random.insideUnitSphere * 0.05f;

        if (stunTimer <= 0f)
        {
            isStunned = false;
            VanishFor(pendingBanishDuration);
        }
        return true;
    }

    private void HandleStalkEncounter()
    {
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir.normalized), Time.deltaTime * 6f);

        stalkTimer -= Time.deltaTime;
        float dist = Vector3.Distance(transform.position, player.position);
        if (dist < 6.0f || stalkTimer <= 0f)
        {
            isStalkEncounter = false;
            if (ghostCollider != null) ghostCollider.enabled = true;
            PlayOneShot(whisperClip, 0.65f);
            VanishFor(5.0f);
        }
    }

    private bool HandleVanishCycle()
    {
        if (isVanished)
        {
            reappearTimer -= Time.deltaTime;
            if (reappearTimer <= 0f)
            {
                isVanished = false;
                if (patrolPoints != null && patrolPoints.Length > 0)
                {
                    Transform chosen = PickFarthestOrRandomPatrolPoint();
                    WarpTo(chosen.position);
                }
                SetVisualsVisible(true);
                if (ghostCollider != null) ghostCollider.enabled = true;
                PlayOneShot(whisperClip, 0.55f);
            }
            return true;
        }

        if (!chasing && !isStalkEncounter && patrolPoints != null && patrolPoints.Length > 1)
        {
            vanishTimer += Time.deltaTime;
            if (vanishTimer >= 22f)
            {
                vanishTimer = 0f;
                VanishFor(3.5f);
                return true;
            }
        }
        return false;
    }

    private void VanishFor(float duration)
    {
        isVanished = true;
        reappearTimer = duration;
        SetVisualsVisible(false);
        if (ghostCollider != null) ghostCollider.enabled = false;
        if (agent != null && agent.enabled && agent.isOnNavMesh)
            agent.ResetPath();
    }

    private void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        Transform wp = patrolPoints[patrolIndex];
        MoveToward(wp.position, patrolSpeed);

        Vector3 flatSelf = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 flatWp = new Vector3(wp.position.x, 0f, wp.position.z);
        if (Vector3.Distance(flatSelf, flatWp) < 0.75f)
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
    }

    private void MoveToward(Vector3 target, float speed)
    {
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.speed = speed;
            agent.SetDestination(target);
            return;
        }

        Vector3 flatTarget = new Vector3(target.x, transform.position.y, target.z);
        Vector3 dir = flatTarget - transform.position;
        if (dir.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation, Quaternion.LookRotation(dir.normalized), Time.deltaTime * 5f);
            transform.position = Vector3.MoveTowards(transform.position, flatTarget, speed * Time.deltaTime);
        }
    }

    private void WarpTo(Vector3 pos)
    {
        if (agent != null && agent.enabled && agent.isOnNavMesh)
            agent.Warp(pos);
        else
            transform.position = pos;
    }

    private Transform PickFarthestOrRandomPatrolPoint()
    {
        if (player == null || patrolPoints.Length == 1)
            return patrolPoints[Random.Range(0, patrolPoints.Length)];

        Transform best = patrolPoints[0];
        float bestDist = -1f;
        foreach (Transform wp in patrolPoints)
        {
            float d = Vector3.Distance(wp.position, player.position);
            if (d > bestDist && Random.value > 0.25f)
            {
                bestDist = d;
                best = wp;
            }
        }
        return best;
    }

    private bool HasLineOfSight()
    {
        Vector3 origin = transform.position + Vector3.up * 1.4f;
        Vector3 target = player.position + Vector3.up * 1.4f;
        if (Physics.Linecast(origin, target, out RaycastHit hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            return hit.transform == player || hit.transform.IsChildOf(player);
        }
        return true;
    }

    private void UpdateFloatingVisual()
    {
        if (visualRoot == null) return;
        float bob = Mathf.Sin(Time.time * 2.5f) * 0.08f;
        float sway = Mathf.Sin(Time.time * 1.7f) * 4f;
        visualRoot.localPosition = visualBaseLocalPos + new Vector3(0f, bob, 0f);
        visualRoot.localRotation = Quaternion.Euler(0f, 0f, sway);
    }

    private void UpdateAtmosphericAudio()
    {
        if (audioSource == null) return;
        float dist = Vector3.Distance(transform.position, player.position);

        if (breathingClip != null && dist <= 14f)
        {
            breathingTimer -= Time.deltaTime;
            if (breathingTimer <= 0f)
            {
                breathingTimer = Random.Range(4.5f, 7.5f);
                audioSource.pitch = Random.Range(0.9f, 1.05f);
                audioSource.PlayOneShot(breathingClip, 0.45f);
            }
        }

        if (heartbeatClip != null && dist <= 12f)
        {
            heartbeatTimer -= Time.deltaTime;
            if (heartbeatTimer <= 0f)
            {
                float t = Mathf.InverseLerp(12f, 2f, dist);
                heartbeatTimer = Mathf.Lerp(1.1f, 0.42f, t);
                audioSource.pitch = 1f;
                audioSource.PlayOneShot(heartbeatClip, Mathf.Lerp(0.25f, 0.85f, t));
            }
        }
    }

    private void SetVisualsVisible(bool visible)
    {
        if (childRenderers != null)
        {
            foreach (Renderer r in childRenderers)
            {
                if (r != null) r.enabled = visible;
            }
        }
        if (ghostGlowLight != null)
            ghostGlowLight.enabled = visible;
    }

    private void PlayOneShot(AudioClip clip, float vol)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.pitch = Random.Range(0.92f, 1.08f);
            audioSource.PlayOneShot(clip, vol);
        }
    }
}
