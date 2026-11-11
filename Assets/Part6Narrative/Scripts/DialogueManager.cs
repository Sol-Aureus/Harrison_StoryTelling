using UnityEngine;
using Ink.Runtime;
using System.Collections.Generic;
using UnityEngine.UIElements;
using System;
using Ink.UnityIntegration;

public class DialogueManager : MonoBehaviour
{
    // This is a way to refer to this script from anywhere
    public static DialogueManager instance;

    //
    [SerializeField]
    private DialogueUIManager uiManager;

    // A scene is a file with a "conversation" or narrative. Basically an ink file
    [SerializeField]
    private InkFile scene;

    // This holds a reference to the active scnee, because we can switch it
    private Story activeScene;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // If the instance doesn't exist, make this one the instance
        if (!instance)
        {
            instance = this;
        }
        else
        {
            // Otherwise kill itself
            Destroy(this);
        }

        // Take the text from the scene file and loat it into a story object
        activeScene = new Story(scene.storyJson);

        // Starts the story
        Next();
    }


    // Update is called once per frame
    void Update()
    {
        
    }


    /// <summary>
    /// 
    /// </summary>
    public void Next()
    {
        // If the scene can continue
        if (activeScene.canContinue)
        {
            // Continue the story and cache what it says
            string line = activeScene.Continue();

            // If there are any tags in the current line
            if (activeScene.currentTags.Count > 0)
            {
                // Get the line from the language loader
                line = DialogueLangaugeLoaderScript.instance.GetLine(activeScene.currentTags[0]);
            }

            // Clear the choice for the line
            uiManager.ClearChoices();

            // If there are choices in the UI
            if (activeScene.currentChoices.Count > 0)
            {
                // Spawn new ones
                for (int i = 0; i < activeScene.currentChoices.Count; i++)
                {
                    //
                    string choiceText = activeScene.currentChoices[i].text;

                    // If there are any tags in the current line
                    if (activeScene.currentTags.Count > 0)
                    {
                        // Get the text from the language loader
                        choiceText = DialogueLangaugeLoaderScript.instance.GetLine(activeScene.currentChoices[i].tags[0]);
                    }

                    // Add the choice with the index that corrisponds to it
                    uiManager.AddChoice(choiceText, i);
                }
            }

            // Disply the text
            uiManager.DisplayText(line);
        }
    }


    /// <summary>
    /// This function tells the active scene the decision made and progresses the story
    /// </summary>
    /// <param name="choice"></param>
    public void MakeChoice(int choice)
    {
        // Tell the active scene what choice was made
        activeScene.ChooseChoiceIndex(choice);

        // Move forward
        Next();
        Next();
    }
}
