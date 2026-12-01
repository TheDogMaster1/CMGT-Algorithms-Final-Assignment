using TMPro;
using UnityEngine;

public class MoneyPresenter : MonoBehaviour
{
    [SerializeField]
    private IntValue money;
    [SerializeField]
    private TextMeshProUGUI moneyText;

    private void OnEnemyDied(EnemyDieEvent enemyDieEvent)
    {
        money.value += enemyDieEvent.enemy.Money;
    }

    private void OnQuestComplete(Quest quest)
    {
        money.value += quest.reward.money;
    }

    private void UpdateText(int valuechange)
    {
        moneyText.text = "€" + money.value.ToString();
    }

    private void Start()
    {
        UpdateText(0);
    }

    private void OnEnable()
    {
        EventBus<EnemyDieEvent>.OnEventPublished += OnEnemyDied;
        QuestObject.onQuestComplete += OnQuestComplete;
        money.onValueChange += UpdateText;
    }
    private void OnDisable()
    {
        EventBus<EnemyDieEvent>.OnEventPublished -= OnEnemyDied;
        QuestObject.onQuestComplete -= OnQuestComplete;
        money.onValueChange -= UpdateText;
    }
}
