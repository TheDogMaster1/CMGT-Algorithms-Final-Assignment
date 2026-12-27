using UnityEngine;

namespace CMGTSA.FSM
{
    public class AttackingEnemyFSM : FSM
    {
        private PathFindMoveToState patrolMoveState;
        private PathFindMoveToState chaseState;
        private IdleState idleState;
        private AttackState attackState;

        private AbstractEnemyMovingStrategy movingStrategy;

        private Transform transform;
        private Transform target;

        public AttackingEnemyFSM(AbstractEnemyMovingStrategy pMovingStrategy, ref Blackboard pBlackBoard)
        {
            transform = pBlackBoard.stateOwnerTransform;
            target = pBlackBoard.target;

            movingStrategy = pMovingStrategy;
            blackboard = pBlackBoard;

            patrolMoveState = new PathFindMoveToState(movingStrategy, blackboard);
            chaseState = new PathFindMoveToState(movingStrategy, blackboard, true, true);
            idleState = new IdleState(blackboard);
            attackState = new AttackState(blackboard.target, blackboard);

            patrolMoveState.transitions.Add(new Transition(patrolMoveState.TargetReached, idleState));
            patrolMoveState.transitions.Add(new Transition(ChaseTargetFound, chaseState));

            idleState.transitions.Add(new Transition(idleState.IdleTimeReached, patrolMoveState));
            idleState.transitions.Add(new Transition(ChaseTargetFound, chaseState));

            chaseState.transitions.Add(new Transition(ChaseTargetLost, idleState));
            chaseState.transitions.Add(new Transition(AttackTargetFound, attackState));

            attackState.transitions.Add(new Transition(() => attackState.FinishedAttacking() && AttackTargetLost(), chaseState));
            attackState.transitions.Add(new Transition(() => attackState.FinishedAttacking() && !AttackTargetLost(), attackState));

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

        // Returns true if the player is too far to chase or is hidden.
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
