using UnityEngine;

public abstract class PlayerObserver : MonoBehaviour
{
    protected abstract void OnPlayerHit(PlayerData playerData, Enemy enemy);

    protected abstract void OnLevelUp(PlayerData playerData);

    protected abstract void OnGameOver();

    private void OnEnable()
    {
        PlayerController.onPlayerHit += OnPlayerHit;
        PlayerController.onLevelUp += OnLevelUp;
        PlayerController.onGameOver += OnGameOver;
    }

    private void OnDisable()
    {
        PlayerController.onPlayerHit -= OnPlayerHit;
        PlayerController.onLevelUp -= OnLevelUp;
        PlayerController.onGameOver -= OnGameOver;
    }
}
