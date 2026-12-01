using System.Collections.Generic;

[System.Serializable]
public class QuestProgress
{
    public Quest quest;
    public List<QuestObjective> objectives;

    public QuestProgress(Quest pQuest)
    {
        quest = pQuest;
        objectives = new List<QuestObjective>();
        if (quest == null) return;
        foreach (var obj in quest.objectives)
        {
            objectives.Add(new QuestObjective
            {
                objectiveID = obj.objectiveID,
                description = obj.description,
                type = obj.type,
                neededAmount = obj.neededAmount,
                currentAmount = 0
            });
        }
    }

    public string questID => quest.questID;
}
