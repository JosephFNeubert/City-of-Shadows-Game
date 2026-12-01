using Microsoft.Win32.SafeHandles;
using UnityEngine;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] public string sceneName;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameController.changeScene(sceneName);
        }
    }
}
