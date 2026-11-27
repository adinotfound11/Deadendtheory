using UnityEngine;

// Exit door that needs every fuse
public class ExitDoor : MonoBehaviour, IInteractable
{
    // Win only if all fuses collected
    public void Interact()
    {
        if (GameManager.instance.HasAllFuses())
        {
            GameManager.instance.Win();
        }
    }

    // Text changes when unlocked
    public string GetPrompt()
    {
        if (GameManager.instance.HasAllFuses())
        {
            return "Press E to escape";
        }

        return "Locked - find all the fuses";
    }
}
