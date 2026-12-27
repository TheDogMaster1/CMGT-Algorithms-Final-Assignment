using UnityEngine;
using UnityEngine.AI;

namespace CMGTSA.FSM
{
    public class PathFindMoveToState : State
    {
        private bool followMovingTarget;
        private bool hasWeapon;
        private Vector2 initHBOffset;
        private Vector2 initHBSize;

        private AbstractEnemyMovingStrategy movingStrategy;
        public PathFindMoveToState(AbstractEnemyMovingStrategy pMovingStrategy,  Blackboard pBlackboard, bool pFollowMovingTarget = false, bool pHasWeapon = false)
        {
            movingStrategy = pMovingStrategy;
            blackboard = pBlackboard;
            followMovingTarget = pFollowMovingTarget;
            hasWeapon = pHasWeapon;
            if (pBlackboard.attackHitBox != null)
            {
                initHBOffset = pBlackboard.attackHitBox.offset;
                initHBSize = pBlackboard.attackHitBox.size;
            }
        }
        public override void Enter()
        {
            base.Enter();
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
            movingStrategy.PlayerLost();
        }

        // Called every frame to update movement toward the target.
        // The destination is updated only if the target is moving.
        public override void Step()
        {
            base.Step();
            if (blackboard.rigidBody == null || blackboard.attackHitBox == null || !followMovingTarget || !hasWeapon) return;
            Vector3 moveVector = blackboard.rigidBody.linearVelocity.normalized;
            float linVelocityDot = Vector2.Dot(moveVector, Vector2.up);
            if (linVelocityDot > 0.5f) SetAttackHitBox(initHBOffset, initHBSize); //up
            if (linVelocityDot < -0.5f) SetAttackHitBox(initHBOffset * -1, initHBSize); // down
            if (linVelocityDot < 0.5f && linVelocityDot > -0.5f && moveVector.x > 0f) SetAttackHitBox(new Vector2(initHBOffset.y, initHBOffset.x), new Vector2(initHBSize.y, initHBSize.x)); // right
            if (linVelocityDot < 0.5f && linVelocityDot > -0.5f && moveVector.x < 0f) SetAttackHitBox(new Vector2(initHBOffset.y, initHBOffset.x) * - 1, new Vector2(initHBSize.y, initHBSize.x)); // left
        }

        private void SetAttackHitBox(Vector2 offset, Vector2 Size)
        {
            blackboard.attackHitBox.offset = offset;
            blackboard.attackHitBox.size = Size;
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
