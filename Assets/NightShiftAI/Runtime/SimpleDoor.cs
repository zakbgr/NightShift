using UnityEngine;

/// <summary>
/// Hinged door that smoothly rotates open/closed and plays a creak sound.
/// </summary>
public class SimpleDoor : MonoBehaviour
{
    public float openAngle = 92f;
    public float smooth = 5.5f;
    public AudioSource audioSource;
    public AudioClip doorClip;

    private bool isOpen;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    public bool IsOpen => isOpen;

    private void Awake()
    {
        closedRotation = transform.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    public void Toggle()
    {
        SetOpen(!isOpen, true);
    }

    public void SetOpen(bool open, bool playSound = true)
    {
        if (isOpen == open) return;
        isOpen = open;
        if (playSound && audioSource != null && doorClip != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(doorClip, 0.7f);
        }
    }

    private void Update()
    {
        Quaternion target = isOpen ? openRotation : closedRotation;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, target, Time.deltaTime * smooth);
    }
}
