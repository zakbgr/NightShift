using UnityEngine;

/// <summary>
/// Collectible patient file dossier with a short narrative clue.
/// </summary>
public class PatientFile : MonoBehaviour
{
    public string fileTitle = "Patient File";
    [TextArea(2, 3)]
    public string fileDescription = "Patient showed severe paranoia before the evacuation.";
    public float rotationSpeed = 28f;
    public AudioClip pickupClip;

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
        pos.y = startY + Mathf.Sin(Time.time * 2.2f) * 0.03f;
        transform.position = pos;
    }

    public void Collect()
    {
        if (collected) return;
        collected = true;

        if (pickupClip != null)
            AudioSource.PlayClipAtPoint(pickupClip, transform.position, 0.85f);

        if (NightShiftGameManager.Instance != null)
            NightShiftGameManager.Instance.CollectFile(fileTitle, fileDescription);

        Destroy(gameObject);
    }
}
