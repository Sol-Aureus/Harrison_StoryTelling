using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DialogueUIManager : MonoBehaviour
{
    // A reference to the text mesh pro component
    [SerializeField]
    private TextMeshProUGUI textObject;

    // The prefab of the button that players press to make decisions
    [SerializeField]
    private Transform buttonPrefab;

    // The area where the buttons get spawned
    [SerializeField]
    private GameObject buttonArea;

    /// <summary>
    /// Call this function to display a message on the dialogue text box
    /// </summary>
    /// <param name="text">The text to be displayed</param>
    public void DisplayText(string text)
    {
        textObject.text = text;
    }

    /// <summary>
    /// Adds a choice with the specified text and associated value.
    /// </summary>
    /// <param name="text">The display text for the choice.</param>
    /// <param name="choice">The value associated with the choice.</param>
    public void AddChoice(string text, int choice)
    {
        // Create the button
        Transform newButton = Instantiate(buttonPrefab, buttonArea.transform);

        // Set ut up so when clicked, it calls the MakeChoice function
        newButton.GetComponent<Button>()
            .onClick.AddListener(() => DialogueManager.instance.MakeChoice(choice));

        newButton.GetComponentInChildren<TextMeshProUGUI>().text = text;
    }

    
    public void ClearChoices()
    {
        // Get an array with all the objects parented to the area and the area itself
        Button[] buttons = buttonArea.transform.GetComponentsInChildren<Button>();

        // Delete the objects under the button area from last to first
        for (int i = buttons.Length - 1; i >= 0; i--)
        {
            Destroy(buttons[i].gameObject);
        }
    }
}
