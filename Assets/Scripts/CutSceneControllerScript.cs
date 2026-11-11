using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;


public class CutSceneControllerScript : MonoBehaviour
{
    [SerializeField] private PlayableDirector englishCutsceneObject;
    [SerializeField] private PlayableDirector britishCutsceneObject;

    [SerializeField] private GameObject choicePrompt;



    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log(DialogueLangaugeLoaderScript.instance.GetLanguageID());
            if (DialogueLangaugeLoaderScript.instance.GetLanguageID() == 0)
            {
                englishCutsceneObject.Play();
            }
            else
            {
                britishCutsceneObject.Play();
            }
        }
    }

    // Called by a Signal Receiver
    public void OnDecisionPoint()
    {
        if (DialogueLangaugeLoaderScript.instance.GetLanguageID() == 0)
        {
            englishCutsceneObject.Pause();
        }
        else
        {
            britishCutsceneObject.Pause();
        }
        choicePrompt.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void OnChoiceMade(string branchId)
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        choicePrompt.SetActive(false);

        if (DialogueLangaugeLoaderScript.instance.GetLanguageID() == 0)
        {
            englishCutsceneObject.time = GetBranchTime(branchId);
            englishCutsceneObject.Play();
        }
        else
        {
            britishCutsceneObject.time = GetBranchTime(branchId);
            britishCutsceneObject.Play();
        }
    }

    double GetBranchTime(string id)
    {
        TimelineAsset timeline;
        if (DialogueLangaugeLoaderScript.instance.GetLanguageID() == 0)
        {
            timeline = (TimelineAsset)englishCutsceneObject.playableAsset;
        }
        else
        {
            timeline = (TimelineAsset)britishCutsceneObject.playableAsset;
        }

        foreach (BranchMarker m in timeline.markerTrack.GetMarkers())
            if (m is BranchMarker b && b.id == id)
                return b.time;
        Debug.LogError($"No BranchMarker '{id}'");
        return 0;
    }

    public void EndCutscene()
    {
        if (DialogueLangaugeLoaderScript.instance.GetLanguageID() == 0)
        {
            englishCutsceneObject.Stop();
        }
        else
        {
            britishCutsceneObject.Stop();
        }

        gameObject.SetActive(false);
    }
}