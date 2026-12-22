using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Raycasts from the player camera to detect doors, patient files, the Spirit Seal,
/// inspectable notes, and the hospital exit.
/// </summary>
public class PlayerInteractor : MonoBehaviour
{
    public Camera playerCamera;
    public float interactionDistance = 3.2f;

    public string CurrentPrompt { get; private set; }
    public bool HasTarget => !string.IsNullOrEmpty(CurrentPrompt);

    private SimpleDoor targetDoor;
    private PatientFile targetFile;
    private SpiritSealPickup targetSeal;
    private InspectableNote targetNote;
    private HospitalExit targetExit;
    private SpiritSeal playerSeal;

    private void Awake()
    {
        playerSeal = GetComponent<SpiritSeal>();
    }

    private void Update()
    {
        CurrentPrompt = string.Empty;
        targetDoor = null;
        targetFile = null;
        targetSeal = null;
        targetNote = null;
        targetExit = null;

        if (NightShiftGameManager.Instance != null && NightShiftGameManager.Instance.IsGameplayBlocked)
            return;

        if (playerCamera == null) return;

        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward,
            out RaycastHit hit, interactionDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
        {
            if ((targetDoor = hit.collider.GetComponentInParent<SimpleDoor>()) != null)
            {
                CurrentPrompt = targetDoor.IsOpen ? "[E] Close Door" : "[E] Open Door";
            }
            else if ((targetFile = hit.collider.GetComponentInParent<PatientFile>()) != null)
            {
                CurrentPrompt = "[E] Collect " + targetFile.fileTitle;
            }
            else if ((targetSeal = hit.collider.GetComponentInParent<SpiritSealPickup>()) != null)
            {
                CurrentPrompt = "[E] Pick up Spirit Seal";
            }
            else if ((targetNote = hit.collider.GetComponentInParent<InspectableNote>()) != null)
            {
                CurrentPrompt = "[E] Read " + targetNote.noteTitle;
            }
            else if ((targetExit = hit.collider.GetComponentInParent<HospitalExit>()) != null)
            {
                bool unlocked = NightShiftGameManager.Instance != null && NightShiftGameManager.Instance.CanEscape();
                CurrentPrompt = unlocked
                    ? "[E] Open Emergency Exit"
                    : "[E] Emergency Exit (Locked)";
            }
        }

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (targetDoor != null) targetDoor.Toggle();
            else if (targetFile != null) targetFile.Collect();
            else if (targetSeal != null) targetSeal.Collect(playerSeal);
            else if (targetNote != null) targetNote.Inspect();
            else if (targetExit != null) targetExit.TryEscape();
        }
    }
}
