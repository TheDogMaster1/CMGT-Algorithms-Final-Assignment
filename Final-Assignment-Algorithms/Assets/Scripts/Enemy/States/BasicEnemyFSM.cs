using UnityEngine;

namespace CMGTSA.FSM
{
    public class BasicEnemyFSM : FSM
    {
        private PathFindMoveToState patrolMoveState;
        private PathFindMoveToState chaseState;
        private IdleState idleState;

        private AbstractEnemyMovingStrategy movingStrategy;

        private Transform transform;
        private Transform target;

        public BasicEnemyFSM(AbstractEnemyMovingStrategy pMovingStrategy, ref Blackboard pBlackBoard)
        {
            transform = pBlackBoard.stateOwnerTransform;
            target = pBlackBoard.target;

            movingStrategy = pMovingStrategy;
            blackboard = pBlackBoard;

            patrolMoveState = new PathFindMoveToState(movingStrategy, blackboard);
            chaseState = new PathFindMoveToState(movingStrategy, blackboard, true);
            idleState = new IdleState(blackboard);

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
            if (blackboard.testlog) Debug.Log("Entering new state");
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
    }
}
