using UnityEngine;

/// <summary>
/// Environmental storytelling note or clipboard that reveals hospital lore and clues on [E].
/// </summary>
public class InspectableNote : MonoBehaviour
{
    public string noteTitle = "Night Shift Memo";
    [TextArea(2, 4)]
    public string noteText = "Ward 102 reported strange noises. A Spirit Seal was left on the nightstand.";
    public AudioClip readClip;

    public void Inspect()
    {
        if (readClip != null)
            AudioSource.PlayClipAtPoint(readClip, transform.position, 0.7f);

        if (NightShiftGameManager.Instance != null)
            NightShiftGameManager.Instance.ShowTemporaryMessage($"{noteTitle}: \"{noteText}\"", 5.5f);
    }
}
