using Microsoft.Win32.SafeHandles;
using UnityEngine;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] private Transform location;

    private void OnTriggerEnter(Collider other)
    {
    StarterAssets.FirstPersonController player = other.GetComponentInParent<StarterAssets.FirstPersonController>();

        if (player == null)
            return;

        if (location == null)
        {
            Debug.LogError("SceneChanger: Location has not been assigned!");
            return;
        }

        CharacterController controller = player.GetComponent<CharacterController>();

        // Temporarily disable the CharacterController.
        if (controller != null)
            controller.enabled = false;

        // Move the entire player.
        player.transform.SetPositionAndRotation(
            location.position,
            location.rotation
        );

        // Re-enable the CharacterController.
        if (controller != null)
            controller.enabled = true;
    }
}
