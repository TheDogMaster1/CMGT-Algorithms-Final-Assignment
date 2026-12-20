using TMPro;
using UnityEngine;

public class TextCurrentLevelPresenter : AbstractCurrentLevelPresenter
{
    [SerializeField]
    private TextMeshProUGUI levelText;
    protected override void PresentCurrentLevel(int level)
    {
        levelText.text = level.ToString();
    }
}
