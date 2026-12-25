using UnityEngine;
using System;

namespace CMGTSA.FSM
{
    /// <summary>
    /// A state that does the attack logic.
    /// </summary>
    public class AttackState : State
    {
        private Transform transform;
        private Transform target;
        public static Action onAttack;
        private float attackStartTime;

        public AttackState(Transform pTarget, Blackboard pBlackboard)
        {
            transform = pBlackboard.stateOwnerTransform;
            target = pTarget;
            blackboard = pBlackboard;
        }

        public override void Enter()
        {
            base.Enter();
            attackStartTime = Time.time;
            //onAttack?.Invoke();
            blackboard.enemyAnimator.OnAttack();
            Debug.Log(transform.gameObject.name + " is attacking " + target.gameObject.name);
        }

        public override void Exit()
        {
            base.Exit();
            blackboard.enemyAnimator.OnAttackFinish();
        }

        public bool FinishedAttacking()
        {
            return Time.time > attackStartTime + blackboard.attackInterval;
        }
    }
}
