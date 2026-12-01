using System;
using UnityEngine;

public class PlayerLevelController : MonoBehaviour
{
    public event Action<int> onLevelUp;

    public delegate void OnXpChange(int currentXp, int maxXp);
    public static event OnXpChange onXpChange;

    [Header("PlayerDamageStats")]
    [SerializeField]
    private DamageData initialDamageData;
    private DamageData damageData;
    [SerializeField]
    private int damageincrease;

    [Header("LevelStats")]
    [SerializeField]
    private int[] levelXpRequirements;

    [SerializeField]
    private int currentXp = 0;

    [Min(1)]
    private int currentLevel = 1;

    private void Start()
    {
        damageData = initialDamageData;
        onXpChange?.Invoke(0, 1);
    }

    private void OnEnemyDeath(EnemyDieEvent enemyDieEvent)
    {
        ChangeXp(enemyDieEvent.enemy.Xp);
    }

    private void OnQuestComplete(Quest quest)
    {
        Debug.Log($"handed in quest with {quest.reward.xp}");
        ChangeXp(quest.reward.xp);
    }

    private void ChangeXp(int xp)
    {
        if (currentLevel <= levelXpRequirements.Length)
        {
            currentXp += xp;

            int previousLevel = currentLevel;

            while (currentXp >= levelXpRequirements[currentLevel - 1])
            {
                currentXp -= levelXpRequirements[currentLevel - 1];
                damageData.damage += damageincrease;

                currentLevel++;

                if (currentLevel > levelXpRequirements.Length)
                {
                    break;
                }
            }

            if (previousLevel < currentLevel)
            {
                Debug.Log("leveled up to level " + currentLevel);
                onLevelUp?.Invoke(currentLevel);
            }

            if (currentLevel != levelXpRequirements.Length + 1)
            {
                //xpBar.fillAmount = (float)currentXp / (float)levelXpRequirements[currentLevel - 1];
                onXpChange?.Invoke(currentXp, levelXpRequirements[currentLevel - 1]);
            }
            else onXpChange?.Invoke(1, 1);
        }
    }

    public DamageData GetDamageData()
    {
        return damageData;
    }

    private void OnEnable()
    {
        EventBus<EnemyDieEvent>.OnEventPublished += OnEnemyDeath;
        QuestObject.onQuestComplete += OnQuestComplete;
    }

    private void OnDisable()
    {
        EventBus<EnemyDieEvent>.OnEventPublished -= OnEnemyDeath;
        QuestObject.onQuestComplete -= OnQuestComplete;
    }

}
