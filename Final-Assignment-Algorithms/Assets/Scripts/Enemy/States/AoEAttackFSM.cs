using UnityEngine;

namespace CMGTSA.FSM
{
    public class AoEAttackFSM : AbstractBossFSM
    {
        private PathFindMoveToState moveToAttackState;
        private AoEAttackState aoEAttackState;

        private Transform transform;
        private Transform target;

        private Enemy enemy;
        public AoEAttackFSM(BossBlackboard pBossBlackboard, AbstractEnemyMovingStrategy movingStrategy, Enemy pEnemy)
        {
            bossBlackboard = pBossBlackboard;
            transform = bossBlackboard.stateOwnerTransform;
            target = bossBlackboard.target;
            enemy = pEnemy;

            moveToAttackState = new PathFindMoveToState(movingStrategy, bossBlackboard, true);
            aoEAttackState = new AoEAttackState(bossBlackboard, target, enemy);
            idleState = new IdleState(bossBlackboard);

            moveToAttackState.transitions.Add(new Transition(InAttackRange, aoEAttackState));
            aoEAttackState.transitions.Add(new Transition(aoEAttackState.FinishedAttacking, idleState));
            idleState.transitions.Add(new Transition(idleState.IdleTimeReached, idleState));

            idleState.onExit += SetExitTrue;
        }

        public override void Enter()
        {
            base.Enter();
            currentState = moveToAttackState;
            currentState.Enter();
        }

        private bool InAttackRange()
        {
            return Vector3.Distance(transform.position, target.position) < bossBlackboard.aoEAttackDistance / 2;
        }
    }
}
