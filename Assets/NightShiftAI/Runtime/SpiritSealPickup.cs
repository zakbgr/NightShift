using UnityEngine;

/// <summary>
/// World pickup for the Spirit Seal talisman found inside the hospital.
/// </summary>
public class SpiritSealPickup : MonoBehaviour
{
    public AudioClip pickupClip;
    public float rotationSpeed = 40f;

    private bool collected;
    private float startY;

    private void Start()
    {
        startY = transform.position.y;
    }

    private void Update()
    {
        if (collected) return;
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
        Vector3 pos = transform.position;
        pos.y = startY + Mathf.Sin(Time.time * 2.8f) * 0.035f;
        transform.position = pos;
    }

    public void Collect(SpiritSeal playerSeal)
    {
        if (collected) return;
        collected = true;

        if (pickupClip != null)
            AudioSource.PlayClipAtPoint(pickupClip, transform.position, 0.9f);

        if (playerSeal != null)
            playerSeal.GrantSeal();

        if (NightShiftGameManager.Instance != null)
            NightShiftGameManager.Instance.ShowTemporaryMessage(
                "Spirit Seal acquired (3 uses). Press [Q] when the ghost approaches!", 4.5f);

        Destroy(gameObject);
    }
}
