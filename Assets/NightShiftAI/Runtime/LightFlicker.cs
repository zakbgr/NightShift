using UnityEngine;

/// <summary>
/// Subtle fluorescent light flicker with support for scripted horror power surges.
/// </summary>
public class LightFlicker : MonoBehaviour
{
    public Light targetLight;
    public float baseIntensity = 1.1f;
    public float flickerAmount = 0.35f;
    public float flickerSpeed = 8f;

    private float surgeTimer;
    private Color originalColor = Color.white;

    private void Start()
    {
        if (targetLight == null) targetLight = GetComponent<Light>();
        if (targetLight != null)
        {
            baseIntensity = targetLight.intensity;
            originalColor = targetLight.color;
        }
    }

    public void TriggerSurge(float duration)
    {
        surgeTimer = Mathf.Max(surgeTimer, duration);
    }

    public void SetEmergencyTint(Color tint)
    {
        if (targetLight != null)
            targetLight.color = tint;
    }

    public void ResetTint()
    {
        if (targetLight != null)
            targetLight.color = originalColor;
    }

    private void Update()
    {
        if (targetLight == null) return;

        if (surgeTimer > 0f)
        {
            surgeTimer -= Time.deltaTime;
            float spike = Mathf.PerlinNoise(Time.time * 28f, transform.position.z) > 0.45f ? 0.15f : 1.25f;
            targetLight.intensity = baseIntensity * spike;
            return;
        }

        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0.37f + transform.position.z * 0.1f);
        targetLight.intensity = baseIntensity * Mathf.Lerp(1f - flickerAmount, 1f, noise);
    }
}
