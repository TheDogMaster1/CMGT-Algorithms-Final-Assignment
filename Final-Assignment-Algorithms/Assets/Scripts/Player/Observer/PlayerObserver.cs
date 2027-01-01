using UnityEngine;

public abstract class PlayerObserver : MonoBehaviour
{
    protected abstract void OnPlayerHit(PlayerData playerData, Vector3 hitPos, int damage);

    protected abstract void OnLevelUp(PlayerData playerData);

    protected abstract void OnHeal(PlayerData playerData);

    protected abstract void OnGameOver();

    private void OnEnable()
    {
        PlayerController.onPlayerHit += OnPlayerHit;
        PlayerController.onLevelUp += OnLevelUp;
        PlayerController.onGameOver += OnGameOver;
        PlayerController.onHeal += OnHeal;
    }

    private void OnDisable()
    {
        PlayerController.onPlayerHit -= OnPlayerHit;
        PlayerController.onLevelUp -= OnLevelUp;
        PlayerController.onGameOver -= OnGameOver;
        PlayerController.onHeal -= OnHeal;
    }
}
