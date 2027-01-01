using CMGTSA.FSM;
using UnityEngine;

public class BossAnimationController : EnemyAnimationController
{
    private void PlayBossAttackAnimation(string animationName)
    {
        animator.Play(animationName);
    }


    private void OnEnable()
    {
        strategy.onMove += OnMove;
        AbstractBossAttackState.onAttackStart += PlayBossAttackAnimation;
    }

    private void OnDisable()
    {
        strategy.onMove -= OnMove;
        AbstractBossAttackState.onAttackStart -= PlayBossAttackAnimation;
    }
}
