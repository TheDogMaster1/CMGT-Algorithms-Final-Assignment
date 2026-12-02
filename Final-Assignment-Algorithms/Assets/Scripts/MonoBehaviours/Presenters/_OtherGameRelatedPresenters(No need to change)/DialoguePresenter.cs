using UnityEngine;
using TMPro;

/// <summary>
/// Present dialogues in GUI.
/// </summary>
public class DialoguePresenter : MonoBehaviour
{

    [SerializeField]
    private TextMeshProUGUI dialogue;

    public void PresentDialogue(string text)
    {
        gameObject.SetActive(true);
        dialogue.text = text;
    }
}
