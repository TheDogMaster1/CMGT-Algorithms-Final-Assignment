using UnityEngine;

public abstract class PlayerObserver : MonoBehaviour
{
    [SerializeField]
    private PlayerController playerController;

    protected abstract void OnPlayerHit(PlayerData playerData, Enemy enemy);

    protected abstract void OnLevelUp(PlayerData playerData);

    protected abstract void OnGameOver();

    private void OnEnable()
    {
        playerController.onPlayerHit += OnPlayerHit;
        playerController.onLevelUp += OnLevelUp;
        PlayerController.onGameOver += OnGameOver;
    }

    private void OnDisable()
    {
        playerController.onPlayerHit -= OnPlayerHit;
        playerController.onLevelUp -= OnLevelUp;
        PlayerController.onGameOver -= OnGameOver;
    }
}
