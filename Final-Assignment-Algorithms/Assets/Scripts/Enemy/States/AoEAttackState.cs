using System;
using UnityEngine;

namespace CMGTSA.FSM
{
    public class AoEAttackState : AbstractBossAttackState
    {
        private Transform transform;
        private Transform target;

        private Enemy enemy;
        private float attackStartTime;
        private bool attacked = false;

        public AoEAttackState(BossBlackboard pBlackBoard, Transform pTarget, Enemy pEnemy) 
        { 
            bossBlackboard = pBlackBoard;
            transform = pBlackBoard.stateOwnerTransform;
            target = pTarget;
            enemy = pEnemy;
        }

        public override void Enter()
        {
            base.Enter();
            attackStartTime = Time.time;
            attacked = false;
            onAttackStart?.Invoke("AoEAttack");
        }

        public override void Step()
        {
            base.Step();
            if (!attacked && Time.time > attackStartTime + bossBlackboard.aoEAttackTime)
            {
                if (Vector3.Distance(transform.position, target.position) < bossBlackboard.aoEAttackDistance)
                {
                    EventBus<PlayerHitEvent>.Publish(new PlayerHitEvent(transform.position, enemy.DamageData.damage));
                }
                attacked = true;
            }
        }
        public bool FinishedAttacking()
        {
            return Time.time > attackStartTime + bossBlackboard.aoEAnimationDuration;
        }
    }
}
