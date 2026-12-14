using UnityEngine;
using UnityEngine.AI;

namespace CMGTSA.FSM
{
    public class PathFindMoveToState : State
    {
        private bool followMovingTarget;

        private AbstractEnemyMovingStrategy movingStrategy;
        public PathFindMoveToState(AbstractEnemyMovingStrategy pMovingStrategy,  Blackboard pBlackboard, bool pFollowMovingTarget = false)
        {
            movingStrategy = pMovingStrategy;
            blackboard = pBlackboard;
            followMovingTarget = pFollowMovingTarget;
        }
        public override void Enter()
        {
            base.Enter();
            movingStrategy.SetIdle(false);
            if (!followMovingTarget)
            {
                movingStrategy.MoveToStaticTarget(blackboard.targetPosition);
                switch (movingStrategy)
                {
                    case PathFindMovingStrategy pathfinder:
                        blackboard.targetPosition = pathfinder.SetBlackBoardTarget(blackboard.targetPosition);
                        break;
                }
            }
            else
            {
                movingStrategy.MoveToMovingTarget(blackboard.target);
            }
        }

        // Called when the state is exited.
        // Disables the NavMeshAgent to stop movement.
        public override void Exit()
        {
            base.Exit();
            movingStrategy.SetIdle(true);
            movingStrategy.PlayerLost();
        }

        // Called every frame to update movement toward the target.
        // The destination is updated only if the target is moving.
        public override void Step()
        {
            base.Step();
        }

        // Checks whether the agent has reached the target (static or moving).
        // Uses the blackboard's distance threshold to determine proximity.
        public bool TargetReached()
        {
            if (!followMovingTarget)
            {
                return Vector3.Distance(blackboard.stateOwnerTransform.position, blackboard.targetPosition) < blackboard.distanceThreshold;
            }
            else
            {
                return Vector3.Distance(blackboard.stateOwnerTransform.position, blackboard.target.position) < blackboard.distanceThreshold;
            }
        }
    }
}
