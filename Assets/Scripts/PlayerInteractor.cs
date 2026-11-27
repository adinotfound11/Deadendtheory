using UnityEngine;
using TMPro;

// E to use and click to carry
public class PlayerInteractor : MonoBehaviour
{
    public Camera playerCamera;
    public float interactionDistance = 3; // How far it reaches
    public TextMeshProUGUI promptText;

    Carryable holding; // Thing being carried

    // Drop still works while paused
    void Update()
    {
        if (holding != null && Input.GetMouseButtonUp(0))
        {
            holding.Drop();
            holding = null;
        }

        // Hide prompt when paused
        if (Time.timeScale == 0)
        {
            promptText.text = "";
            return;
        }

        promptText.text = LookAtThings();
    }

    // Checks what the player looks at
    string LookAtThings()
    {
        // Ray out of the camera
        RaycastHit hit;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, interactionDistance) == false)
        {
            return "";
        }

        // Things like the door
        IInteractable usable = hit.collider.GetComponent<IInteractable>();
        if (usable != null)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                usable.Interact();
            }

            return usable.GetPrompt();
        }

        // Things the player can carry
        Carryable carryable = hit.collider.GetComponent<Carryable>();
        if (carryable != null)
        {
            // Pick it up on click
            if (holding == null && Input.GetMouseButtonDown(0))
            {
                holding = carryable;
                holding.PickUp(playerCamera.transform);
            }

            return "Hold Left Click to carry";
        }

        return "";
    }
}
