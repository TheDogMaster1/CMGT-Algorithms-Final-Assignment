using TMPro;
using UnityEngine;

public class HPTextPresenter : PlayerObserver
{
    [SerializeField]
    private TextMeshProUGUI healthText;
    protected override void OnPlayerHit(PlayerData playerData, Vector3 hitPos, int damage)
    {
        if (healthText != null)
        {
            healthText.text = $"({playerData.currentHp}, {playerData.maxHp})";
        }
    }

    protected override void OnLevelUp(PlayerData playerData)
    {
        if (healthText != null)
        {
            healthText.text = $"({playerData.currentHp}, {playerData.maxHp})";
        }
    }

    protected override void OnHeal(PlayerData playerData)
    {
        if (healthText != null)
        {
            healthText.text = $"({playerData.currentHp}, {playerData.maxHp})";
        }
    }

    protected override void OnGameOver()
    {
        //nothing needed;
    }
}
