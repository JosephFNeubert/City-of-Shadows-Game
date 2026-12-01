using Unity.VisualScripting;
using UnityEngine;

public class GameStateChanger : MonoBehaviour
{
    // Private helper variables.
    private bool changeState = false;
    private bool hasChangedState = false;

    // Private helper function to set changeState to true on trigger enter.
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            changeState = true;
        }
    }

    // Private helper function to set changeState to false on trigger exit.
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            changeState = false;
        }
    }

    // Function to change state if player is in trigger, E-key pressed, and state has not changed before.
    // Note: Each object with this script can only increment the function a single time.
    private void Update()
    {
        if (changeState && UnityEngine.InputSystem.Keyboard.current.eKey.wasPressedThisFrame && !hasChangedState)
        {
            GameController.incrementGameState();
            hasChangedState = true;
        }
    }
}
