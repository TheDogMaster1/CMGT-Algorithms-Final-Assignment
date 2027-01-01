using UnityEngine;

namespace CMGTSA.FSM
{
    public class ProjectileAttackFSM : AbstractBossFSM
    {
        private PathFindMoveToState moveToAttackState;
        private ProjectileAttackState projectileAttackState;

        private Transform transform;
        private Transform target;

        private Enemy enemy;

        public ProjectileAttackFSM(BossBlackboard pBossBlackboard, AbstractEnemyMovingStrategy movingStrategy, Enemy pEnemy)
        {
            bossBlackboard = pBossBlackboard;
            transform = bossBlackboard.stateOwnerTransform;
            target = bossBlackboard.target;
            enemy = pEnemy;

            moveToAttackState = new PathFindMoveToState(movingStrategy, bossBlackboard);
            projectileAttackState = new ProjectileAttackState(bossBlackboard, target, enemy);
            idleState = new IdleState(bossBlackboard);

            moveToAttackState.transitions.Add(new Transition(moveToAttackState.TargetReached, projectileAttackState));
            projectileAttackState.transitions.Add(new Transition(projectileAttackState.FinishedAttacking, idleState));
            idleState.transitions.Add(new Transition(idleState.IdleTimeReached, idleState));

            moveToAttackState.onEnter += SetNextSeekPosition;
            idleState.onExit += SetExitTrue;
        }

        public override void Enter()
        {
            base.Enter();
            currentState = moveToAttackState;
            currentState.Enter();
        }

        private void SetNextSeekPosition()
        {
            bossBlackboard.targetPosition = bossBlackboard.GetRandomPointAroundSpawnPoint();
        }
    }
}
