using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HPBarPresenter : PlayerObserver
{
    [SerializeField]
    private Image hpBar;
    [SerializeField]
    private Image hpBarWhite;
    [SerializeField]
    private float hpBarWhiteDecreaseSpeed;
    protected override void OnPlayerHit(PlayerData playerData, Vector3 hitPos, int damage)
    {
        ChangeHP(playerData);
        StartCoroutine(ChangeHPWhite(playerData));
    }

    protected override void OnLevelUp(PlayerData playerData)
    {
        ChangeHP(playerData);
        StartCoroutine(ChangeHPWhite(playerData));
    }

    protected override void OnHeal(PlayerData playerData)
    {
        ChangeHPWhite(playerData);
        ChangeHP(playerData);
    }

    protected override void OnGameOver()
    {
        //nothing needed
    }

    private void ChangeHP(PlayerData playerData)
    {
        hpBar.fillAmount = (float)playerData.currentHp / (float)playerData.maxHp;
    }

    private IEnumerator ChangeHPWhite(PlayerData playerData)
    {
        while (hpBarWhite.fillAmount > hpBar.fillAmount)
        {
            float initialFillAmount = hpBarWhite.fillAmount;
            hpBarWhite.fillAmount = Mathf.Lerp(initialFillAmount, 
                hpBar.fillAmount, 
                (1/ (float)playerData.maxHp) * hpBarWhiteDecreaseSpeed * Time.deltaTime / (hpBarWhite.fillAmount - hpBar.fillAmount));
            yield return null;
        }
    }
}
