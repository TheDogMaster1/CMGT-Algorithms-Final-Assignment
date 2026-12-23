using TMPro;
using UnityEngine;

public class HPTextPresenter : PlayerObserver
{
    [SerializeField]
    private TextMeshProUGUI healthText;
    protected override void OnPlayerHit(PlayerData playerData, Enemy enemy)
    {
        healthText.text = $"({playerData.currentHp}, {playerData.maxHp})";
    }

    protected override void OnLevelUp(PlayerData playerData)
    {
        healthText.text = $"({playerData.currentHp}, {playerData.maxHp})";
    }

    protected override void OnGameOver()
    {
        //nothing needed;
    }
}
