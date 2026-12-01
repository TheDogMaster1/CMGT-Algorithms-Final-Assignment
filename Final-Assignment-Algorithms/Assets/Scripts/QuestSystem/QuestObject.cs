using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestObject : MonoBehaviour
{
    public static event Action<Quest> onQuestComplete;

    [SerializeField]
    private Quest quest;

    [SerializeField]
    private TextMeshProUGUI questTitle;
    [SerializeField]
    private TextMeshProUGUI questDescription;
    [SerializeField]
    private Button acceptQuestButton;
    [SerializeField]
    private Button abandonQuestButton;
    [SerializeField]
    private Button handInQuestButton;

    private void OnEnable()
    {
        EventBus<NewQuestChosenEvent>.OnEventPublished += UpdateButtons;
    }

    private void OnDisable()
    {
        EventBus<NewQuestChosenEvent>.OnEventPublished -= UpdateButtons;
    }

    public void Init(Quest pQuest)
    {
        quest = pQuest;
        questTitle.text = quest.questName;
        questDescription.text = quest.questDescription;
        SetButtonToAccept();
        if (QuestController.Instance.GetCurrentQuest().quest != null && QuestController.Instance.GetCurrentQuest().questID == pQuest.questID)
        {
            SetButtonToAbandon();
        }
        if (QuestController.Instance.IsQuestComplete(quest))
        {
            SetButtonToHandIn();
        }
    }

    public void ChooseQuest()
    {
        EventBus<NewQuestChosenEvent>.Publish(new NewQuestChosenEvent(quest));
        QuestController.Instance.SetQuest(quest);
    }

    public void AbandonQuest()
    {
        EventBus<NewQuestChosenEvent>.Publish(new NewQuestChosenEvent(null));
        QuestController.Instance.SetQuest(null);
    }

    public void HandInQuest()
    {
        EventBus<NewQuestChosenEvent>.Publish(new NewQuestChosenEvent(null));
        QuestController.Instance.SetQuest(null);
        quest.isComplete = true;
        onQuestComplete?.Invoke(quest);
        Destroy(gameObject);
    }

    public void UpdateButtons(NewQuestChosenEvent newQuestEvent)
    {
        if (newQuestEvent.quest == null || newQuestEvent.quest.questID != quest.questID)
        {
            SetButtonToAccept();
        }
        else
        {
            SetButtonToAbandon();
        }
    }

    private void SetButtonToAccept()
    {
        acceptQuestButton.gameObject.SetActive(true);
        abandonQuestButton.gameObject.SetActive(false);
        handInQuestButton.gameObject.SetActive(false);
    }

    private void SetButtonToAbandon()
    {
        acceptQuestButton.gameObject.SetActive(false);
        abandonQuestButton.gameObject.SetActive(true);
        handInQuestButton.gameObject.SetActive(false);
    }

    private void SetButtonToHandIn()
    {
        acceptQuestButton.gameObject.SetActive(false);
        abandonQuestButton.gameObject.SetActive(false);
        handInQuestButton.gameObject.SetActive(true);
    }
}
