using UnityEngine;

public class PlayerVFXController : PlayerObserver
{
    [SerializeField]
    private Animator _animator;

    [SerializeField]
    private ParticleSystem levelUpParticles;

    private void Start()
    {
        _animator = GetComponentInChildren<Animator>();
    }

    protected override void OnPlayerHit(PlayerData playerData, Vector3 hitPos, int damage)
    {
        if (playerData.invulnerable) return;
        _animator.Play("PlayerHit");
    }

    protected override void OnLevelUp(PlayerData playerData)
    {
        levelUpParticles.Play();
    }

    protected override void OnHeal(PlayerData playerData)
    {
        //should add some healing particles
    }

    protected override void OnGameOver()
    {
        //maybe add a gameover animation
    }
}
