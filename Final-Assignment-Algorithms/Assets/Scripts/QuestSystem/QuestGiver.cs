using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Collider2D))]
public class QuestGiver : MonoBehaviour
{
    [SerializeField]
    private List<Quest> quests;

    [SerializeField]
    private GameObject questMenu;
    [SerializeField]
    private Transform questsParent;

    [SerializeField]
    private GameObject questUIPrefab;

    public void OnInteract()
    {
        if (questMenu.activeSelf) return;
        Debug.Log("Did stuff");
        questMenu.SetActive(true);
        foreach (var quest in quests)
        {
            if (quest == null)
            {
                Debug.LogError("No Quest has been set!");
                return;
            }
            else if (quest.isComplete)
            {
                continue;
            }
            QuestObject questObject = Instantiate(questUIPrefab, questsParent).GetComponent<QuestObject>();
            questObject.Init(quest);
        }
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        //insideRadius = true;
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController.onInteract += OnInteract;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        //insideRadius = false;
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController.onInteract -= OnInteract;
        }
    }

    private void OnDisable()
    {
        PlayerController.onInteract -= OnInteract;
    }
}
