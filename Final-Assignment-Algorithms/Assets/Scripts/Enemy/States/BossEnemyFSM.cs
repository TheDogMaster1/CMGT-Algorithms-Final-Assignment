using System.Collections.Generic;
using UnityEngine;

namespace CMGTSA.FSM
{
    public class BossEnemyFSM : FSM
    {
        private PathFindMoveToState patrolMoveState;
        private PathFindMoveToState chaseState;
        private IdleState idleState;
        private List<AbstractBossFSM> attackFSMs;
        private BossBlackBoard bossBlackboard;

        private AbstractEnemyMovingStrategy movingStrategy;

        private Transform transform;
        private Transform target;

        private Enemy enemy;

        public BossEnemyFSM(AbstractEnemyMovingStrategy pMovingStrategy, ref BossBlackBoard pBlackBoard, List<BossAttackTypes> bossAttacks, Enemy pEnemy)
        {
            transform = pBlackBoard.stateOwnerTransform;
            target = pBlackBoard.target;

            movingStrategy = pMovingStrategy;
            bossBlackboard = pBlackBoard;

            enemy = pEnemy;

            patrolMoveState = new PathFindMoveToState(movingStrategy, blackboard);
            chaseState = new PathFindMoveToState(movingStrategy, blackboard, true, true);
            idleState = new IdleState(blackboard);
            for (int i = 0; i < bossAttacks.Count; i++)
            {
                switch (bossAttacks[i])
                {
                    case BossAttackTypes.AoE:
                        AoEAttackFSM aoEAttackFSM = new AoEAttackFSM(bossBlackboard, movingStrategy, enemy);
                        attackFSMs.Add(aoEAttackFSM);
                        //if (i < bossAttacks.Count - 1)
                        //{
                        //    attackFSMs[i].transitions.Add(new Transition(attackFSMs[i].IdleStateExit, attackFSMs[i + 1]));
                        //}
                        //else
                        //{
                        //    attackFSMs[i].transitions.Add(new Transition(attackFSMs[i].IdleStateExit, attackFSMs[0]));
                        //}
                        break;
                }
            }
            patrolMoveState.transitions.Add(new Transition(patrolMoveState.TargetReached, idleState));
            patrolMoveState.transitions.Add(new Transition(ChaseTargetFound, chaseState));

            idleState.transitions.Add(new Transition(idleState.IdleTimeReached, patrolMoveState));
            idleState.transitions.Add(new Transition(ChaseTargetFound, chaseState));

            chaseState.transitions.Add(new Transition(ChaseTargetLost, idleState));

            patrolMoveState.onEnter += SetNextSeekPosition;
        }
        public override void Enter()
        {
            base.Enter();
            currentState = idleState;
            currentState.Enter();
        }

        private void SetNextSeekPosition()
        {
            blackboard.targetPosition = blackboard.GetRandomPointAroundSpawnPoint();
        }

        private bool ChaseTargetFound()
        {
            return Vector3.Distance(transform.position, target.position) <= blackboard.chaseRange;
        }

        private bool ChaseTargetLost()
        {
            return Vector3.Distance(transform.position, target.position) > blackboard.chaseRange;
        }

        private bool AttackTargetFound()
        {
            return Vector3.Distance(transform.position, target.position) <= blackboard.attackRange;
        }

        private bool AttackTargetLost()
        {
            return Vector3.Distance(transform.position, target.position) > blackboard.attackRange;
        }
    }
}