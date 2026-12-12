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

        public AttackState(Transform pTransform, Transform pTarget, Blackboard pBlackboard)
        {
            transform = pTransform;
            target = pTarget;
            blackboard = pBlackboard;
        }

        public override void Enter()
        {
            base.Enter();
            attackStartTime = Time.time;
            onAttack?.Invoke();
            Debug.Log(transform.gameObject.name + " is attacking " + target.gameObject.name);
        }

        public bool FinishedAttacking()
        {
            return Time.time > attackStartTime + blackboard.attackInterval;
        }
    }
}
