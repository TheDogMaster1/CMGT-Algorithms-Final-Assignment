using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HPBarEnemyHealthPresenter : AbstractEnemyHealthPresenter
{
    [SerializeField]
    private Image hpBar;
    [SerializeField]
    private Image hpBarWhite;
    [SerializeField]
    private float hpBarWhiteDecreaseSpeed;
    protected override void OnEnemyCreated(Enemy enemy)
    {
        ChangeHP(enemy);
        StartCoroutine(ChangeHPWhite(enemy));
    }

    protected override void OnEnemyHit(Enemy enemy, Transform playerTransform)
    {
        ChangeHP(enemy);
        StartCoroutine(ChangeHPWhite(enemy));
    }

    private void ChangeHP(Enemy enemy)
    {
        hpBar.fillAmount = (float)enemy.currentHP / (float)enemy.MaxHP;
    }

    private IEnumerator ChangeHPWhite(Enemy enemy)
    {
        while (hpBarWhite.fillAmount > hpBar.fillAmount)
        {
            float initialFillAmount = hpBarWhite.fillAmount;
            hpBarWhite.fillAmount = Mathf.Lerp(initialFillAmount,
                hpBar.fillAmount, 
                (1 / (float)enemy.MaxHP) * hpBarWhiteDecreaseSpeed * Time.deltaTime / (hpBarWhite.fillAmount - hpBar.fillAmount));
            yield return null;
        }
    }
}
