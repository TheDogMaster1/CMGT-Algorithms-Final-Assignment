using UnityEngine;

public abstract class PlayerObserver : MonoBehaviour
{
    [SerializeField]
    private PlayerController playerController;

    protected abstract void OnPlayerHit(PlayerData playerData, Enemy enemy);

    protected abstract void OnLevelUp(PlayerData playerData);

    private void OnEnable()
    {
        playerController.onPlayerHit += OnPlayerHit;
        playerController.onLevelUp += OnLevelUp;
    }

    private void OnDisable()
    {
        playerController.onPlayerHit -= OnPlayerHit;
        playerController.onLevelUp -= OnLevelUp;
    }
}
