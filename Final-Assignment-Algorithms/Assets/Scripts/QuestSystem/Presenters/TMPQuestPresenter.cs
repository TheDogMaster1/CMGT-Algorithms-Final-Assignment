using TMPro;
using UnityEngine;

public class TMPQuestPresenter : AbstractQuestPresenter
{
    [SerializeField]
    private TextMeshProUGUI questText;
    public override void PresentQuest(QuestProgress questProgress)
    {
        if(questProgress.quest == null)
        {
            questText.text = "No quest selected.";
            Debug.Log("Got the action, no quest selected for now");
            return;
        }
        questText.text = questProgress.quest.questName + "\n";
        Debug.Log("got the action, the quest is " + questProgress.quest);
        foreach (var objective in questProgress.objectives)
        {
            questText.text += objective.description + " (" + objective.currentAmount + "/" + objective.neededAmount + ")\n";
        }
    }
}
