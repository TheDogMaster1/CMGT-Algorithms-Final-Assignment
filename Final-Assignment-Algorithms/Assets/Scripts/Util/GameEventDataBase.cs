using UnityEngine;

public class PlayerHitEvent : EventData
{
    public Vector3 hitPos;
    public int damage;

    public PlayerHitEvent(Vector3 pHitPos, int pDamage)
    {
        name = "PlayerHitEvent";
        hitPos = pHitPos;
        damage = pDamage;
    }
}

public class EnemyDieEvent : EventData
{
    public Enemy enemy;

    public EnemyDieEvent(Enemy pEnemy)
    {
        name = "EnemyDieEvent";
        enemy = pEnemy;
    }
}

public class NewQuestChosenEvent : EventData
{
    public Quest quest;

    public NewQuestChosenEvent(Quest pQuest)
    {
        name = "NewQuestChosenEvent";
        quest = pQuest;
    }
}
