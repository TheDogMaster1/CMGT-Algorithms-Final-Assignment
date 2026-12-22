using CMGTSA.Inventory;
using System;
using UnityEngine;

public class QuestController : MonoBehaviour
{
    public static QuestController Instance { get; private set; }
    [SerializeField]
    private QuestProgress currentQuest;

    [SerializeField]
    private IntValue money;

    public static event Action<QuestProgress> updateQuestProgress;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void OnEnable()
    {
        EventBus<EnemyDieEvent>.OnEventPublished += UpdateEnemyProgress;
        money.onValueChange += UpdateGoldProgress;
        ItemContainer.onGetConsumableItem += UpdateItemProgress;
        ItemObject.onGetConsumableItem += UpdateItemProgress;
        ItemContainer.onGetEquipmentItem += UpdateItemProgress;
        ItemObject.onGetEquipmentItem += UpdateItemProgress;
    }

    private void OnDisable()
    {
        EventBus<EnemyDieEvent>.OnEventPublished -= UpdateEnemyProgress;
        money.onValueChange -= UpdateGoldProgress;
        ItemContainer.onGetConsumableItem -= UpdateItemProgress;
        ItemObject.onGetConsumableItem -= UpdateItemProgress;
        ItemContainer.onGetEquipmentItem -= UpdateItemProgress;
        ItemObject.onGetEquipmentItem -= UpdateItemProgress;
    }

    public void SetQuest(Quest pQuest)
    {
        if (currentQuest.quest == null || pQuest == null || currentQuest.questID != pQuest.questID)
        {
            currentQuest = new QuestProgress(pQuest);
            updateQuestProgress?.Invoke(currentQuest);
        }
    }

    private void UpdateEnemyProgress(EnemyDieEvent enemyDieEvent)
    {
        if (currentQuest.quest == null) return;
        foreach (var objective in currentQuest.objectives)
        {
            if (objective.type != EObjectiveType.killEnemies || int.Parse(objective.objectiveID) != enemyDieEvent.enemy.ID || objective.isCompleted) continue;
            objective.currentAmount++;
            updateQuestProgress?.Invoke(currentQuest);
        }
    }

    private void UpdateGoldProgress(int valueChange)
    {
        if (currentQuest.quest == null) return;
        foreach (var objective in currentQuest.objectives)
        {
            if (objective.type != EObjectiveType.collectGold || objective.isCompleted) continue;
            objective.currentAmount += valueChange;
            updateQuestProgress?.Invoke(currentQuest);
        }
    }

    private void UpdateItemProgress(Item item)
    {
        Debug.Log("Updating item quest");
        if (currentQuest.quest == null) return;
        foreach(var objective in currentQuest.objectives)
        {
            if (objective.type != EObjectiveType.collectItem || objective.objectiveID != item.Id || objective.isCompleted) continue;
            objective.currentAmount++;
            updateQuestProgress?.Invoke(currentQuest);
        }
    }

    public QuestProgress GetCurrentQuest()
    {
        return currentQuest;
    }

    public bool IsQuestComplete(Quest quest)
    {
        if (currentQuest.quest == null || currentQuest.questID != quest.questID) return false;
        foreach (var objective in currentQuest.objectives)
        {
            if (!objective.isCompleted) return false;
        }
        return true;
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            if (currentQuest == null) return;
            foreach (var objective in currentQuest.objectives)
            {
                if (objective.isCompleted) continue;
                objective.currentAmount++;
                updateQuestProgress?.Invoke(currentQuest);
            }
        }
    }
#endif
}
