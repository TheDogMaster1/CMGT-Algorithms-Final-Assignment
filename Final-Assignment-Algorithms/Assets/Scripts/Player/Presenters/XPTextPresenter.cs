using TMPro;
using UnityEngine;

public class XPTextPresenter : AbstractXPPresenter
{
    [SerializeField]
    private TextMeshProUGUI XpText;

    protected override void OnXPChange(int currentXp, int maxXP)
    {
        XpText.text = $"({currentXp}, {maxXP})";
    }
}
