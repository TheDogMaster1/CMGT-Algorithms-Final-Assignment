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

        public static Action onAoEAttackStart;
        public static Action<Enemy> onAttackSucces;
        public AoEAttackState(BossBlackBoard pBlackBoard, Transform pTarget, Enemy pEnemy) 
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
            onAoEAttackStart?.Invoke();
        }

        public override void Step()
        {
            base.Step();
            if (!attacked && Time.time > attackStartTime + 1 + (2 / 3))
            {
                if (Vector3.Distance(transform.position, target.position) < bossBlackboard.aoEAttackDistance)
                {
                    onAttackSucces?.Invoke(enemy);
                }
                attacked = true;
            }
        }
        public bool FinishedAttacking()
        {
            return Time.time > attackStartTime + bossBlackboard.aoEAttackDuration;
        }
    }
}
