using UnityEngine;

public class SceneChanger2 : MonoBehaviour
{
    [SerializeField] private Transform location;
    [SerializeField] private StarterAssets.FirstPersonController player;

    private bool hasTeleported = false;

    private void Update()
    {
        if (GameController.getGameState() != 3 || hasTeleported)
            return;

        CharacterController controller =
            player.GetComponent<CharacterController>();

        // Temporarily disable the CharacterController.
        if (controller != null)
            controller.enabled = false;

        // Teleport the player.
        player.transform.SetPositionAndRotation(
            location.position,
            location.rotation
        );

        // Re-enable the CharacterController.
        if (controller != null)
            controller.enabled = true;

        hasTeleported = true;
    }
}
