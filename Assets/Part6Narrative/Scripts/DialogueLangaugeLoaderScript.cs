using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class DialogueLangaugeLoaderScript : MonoBehaviour
{
    public static DialogueLangaugeLoaderScript instance;

    // The text asset where we'll be loading the language from
    [SerializeField]
    private TextAsset languageFile;

    // Where we'll load the dialogue into
    private Dictionary<string, List<string>> loadedDialogue;

    // A dictionary that will tell us the index of a language
    private Dictionary<string, int> languageIndex;

    //
    private int languageSelected;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        LoadDialogue(); // builds languageIndex and loadedDialogue first
    }

    IEnumerator Start()
    {
        if (instance != this) yield break;

        // Wait for Localization to finish initializing before touching locales
        yield return LocalizationSettings.InitializationOperation;

        SelectLaguage("en-US");
        Debug.Log($"Language changed to {languageSelected}");
    }

    // This function will recieve and ID and return the string of the selected language that corrisponds to it
    public string GetLine(string ID)
    {
        // If we can get the value with the specific ID
        if (loadedDialogue.TryGetValue(ID, out List<string> list))
        {
            // If our language selection is not valid, we return an error
            if(list.Count <= languageSelected)
            {
                return "ERROR::LANGUAGE NOT FOUND";
            }

            // If everything goes well, we return the dialoge text for the ID and language
            return list[languageSelected];
        }

        // If we couldn't find the ID we return an error
        return $"ERROR::DIALOGUE WITH ID: {ID} NOT FOUND";
    }

    public int GetLanguageID()
    {
        return languageSelected;
    }

    //
    public void SelectLaguage(string languageID)
    {
        var locale = LocalizationSettings.AvailableLocales.GetLocale(languageID);
        if (locale == null)
        {
            Debug.LogError($"Locale {languageID} isn't in the Available Locales list.");
            return;
        }
        LocalizationSettings.SelectedLocale = locale;

        if (languageIndex.TryGetValue(languageID, out int value))
        {
            Debug.Log($"Language changed to {languageID} with index {value}");
            languageSelected = value;
            return;
        }

        Debug.LogError($"{gameObject} couldn't change language. Language ID: {languageID} does not exist.");
    }

    private void LoadDialogue()
    {
        // We split the file into lines
        string[] lines = languageFile.text.Split("\n");

        // Starting with the first line, we split it into elements using the commas
        string[] elements = lines[0].Split(",");

        // We initialise the index dictionary
        languageIndex = new Dictionary<string, int>();

        //
        loadedDialogue = new();

        // Assuming the first line is the headers, and the first two columns are not dialogue, we build a dictionary to always know what index corresponds to each language
        for (int i = 2; i < elements.Length; i++)
        {
            languageIndex.Add(elements[i].Trim(), i - 2);
        }

        // Starting with the second line (after the ID) and going through each row:
        for (int x = 1; x < lines.Length - 1; x++)
        {
            // Split the lines into its elements using the commas
            elements = lines[x].Split(",");

            // Get the ID from the first column of the line
            string ID = elements[0];

            // Get the speaker from the second column, though its not being used
            string speaker = elements[1];

            // We initialise the list that's gonna hold the text for each language
            List<string> dialogueText = new();


            // We go throught the third column onwards adding them to the list
            for(int y = 2; y < elements.Length; y++)
            {
                dialogueText.Add(elements[y]);
            }

            // We add the list and its corresponding ID to the loaded dialogue dictionary
            loadedDialogue.Add(ID, dialogueText);
        }
    }
}
