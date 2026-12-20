using UnityEngine;

public abstract class AbstractCurrentLevelPresenter : MonoBehaviour
{
    protected abstract void PresentCurrentLevel(int level);

    private void OnEnable()
    {
        PlayerLevelController.onLevelUp += PresentCurrentLevel;
    }

    private void OnDisable()
    {
        PlayerLevelController.onLevelUp -= PresentCurrentLevel;
    }
}
