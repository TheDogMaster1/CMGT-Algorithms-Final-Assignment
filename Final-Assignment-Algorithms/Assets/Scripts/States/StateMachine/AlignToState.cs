using UnityEngine;

namespace CMGTSA.FSM
{
    /// <summary>
    /// A state that rotates a Transform to align with a target position or a moving target.
    /// </summary>
    public class AlignToState : State
    {
        // The position the object is trying to align to
        private Vector3 targetPosition;

        // Reference to the object's Transform
        private Transform transform;

        // Direction vector from the object to the target
        private Vector3 direction;

        // Sign of the rotation (clockwise or counterclockwise)
        private float rotationSign;

        // Determines whether to continuously track a moving target
        private bool aligningToMovingTarget;

        /// <summary>
        /// Constructor for the AlignToState.
        /// </summary>
        /// <param name="pTransform">The transform of the object to rotate.</param>
        /// <param name="pBlackboard">Shared data container used by states to access and store relevant information.</param>
        /// <param name="pAligningToMovingTarget">Whether the target is moving and should be updated every frame.</param>
        public AlignToState(Transform pTransform, Blackboard pBlackboard, bool pAligningToMovingTarget = false)
        {
            transform = pTransform;
            blackboard = pBlackboard;
            aligningToMovingTarget = pAligningToMovingTarget;
        }

        // Called when entering the state. Sets the initial target position.
        public override void Enter()
        {
            base.Enter();

            // Determine the target position (static or moving) and set it
            if (aligningToMovingTarget)
            {
                SetTarget(blackboard.target.position);
            }
            else
            {
                SetTarget(blackboard.targetPosition);
            }
        }

        // Sets the target position and calculates the direction and rotation sign.
        public void SetTarget(Vector3 pTargetPosition)
        {
            targetPosition = pTargetPosition;

            // Compute the normalized direction vector toward the target
            direction = (targetPosition - transform.position).normalized;

            // Determine whether to rotate clockwise or counterclockwise
            rotationSign = Mathf.Sign(Vector3.Dot(transform.right, direction));
        }

        // Called every frame while the state is active. Rotates the object toward the target.
        public override void Step()
        {
            base.Step();

            // If the target is moving, update its position
            if (aligningToMovingTarget)
            {
                SetTarget(blackboard.target.position);
            }

            // Rotate around the up axis based on direction and speed
            transform.Rotate(transform.up, rotationSign * blackboard.rotateSpeed * Time.deltaTime);
        }

        // Checks if the object is aligned within a threshold (dot product) toward the target.
        // Returns true if aligned within acceptable margin, otherwise false.
        public bool AlignedWithTarget()
        {
            // Dot product close to 1 means the object is almost facing the target direction
            return Vector3.Dot(transform.forward, direction) >= 0.95f;
        }
    }
}