using UnityEngine;

public abstract class AbstractGameOverPresenter : MonoBehaviour
{
    private void OnEnable()
    {
        PlayerController.onGameOver += OnGameOver;
    }
    private void OnDisable()
    {
        PlayerController.onGameOver -= OnGameOver;
    }
    protected abstract void OnGameOver();
}
