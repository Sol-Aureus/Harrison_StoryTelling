using UnityEngine;

public class LanguageButtonRelayScript : MonoBehaviour
{
    public void SelectLanguage(string languageID)
    {
        if (DialogueLangaugeLoaderScript.instance == null)
        {
            Debug.LogError("No DialogueLangaugeLoaderScript instance exists.");
            return;
        }

        DialogueLangaugeLoaderScript.instance.SelectLaguage(languageID);
    }
}