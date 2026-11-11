using UnityEngine;

public class CutSceneControllerScript : MonoBehaviour
{
    [SerializeField] private GameObject englishCutsceneObject;
    [SerializeField] private GameObject britishCutsceneObject;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (DialogueLangaugeLoaderScript.instance.GetLanguageID() == 0)
            {
                britishCutsceneObject.SetActive(true);
            }
            else
            {
                englishCutsceneObject.SetActive(true);
            }
        }
    }
}
