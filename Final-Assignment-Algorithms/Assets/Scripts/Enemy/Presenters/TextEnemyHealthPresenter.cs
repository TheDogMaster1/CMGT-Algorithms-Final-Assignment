using TMPro;
using UnityEngine;

public class TextEnemyHealthPresenter : AbstractEnemyHealthPresenter
{
    [SerializeField]
    private TextMeshProUGUI hpText;
    protected override void OnEnemyCreated(Enemy enemy)
    {
        ChangeHP(enemy);
    }

    protected override void OnEnemyHit(Enemy enemy, Transform playerTransform)
    {
        ChangeHP(enemy);
    }

    private void ChangeHP(Enemy enemy)
    {
        hpText.text = $"({enemy.currentHP}, {enemy.MaxHP})";
    }
}
