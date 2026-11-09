using UnityEngine;

public class CutSceneControllerScript : MonoBehaviour
{
    [SerializeField] private GameObject cutsceneObject;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            cutsceneObject.SetActive(true);
        }
    }
}
