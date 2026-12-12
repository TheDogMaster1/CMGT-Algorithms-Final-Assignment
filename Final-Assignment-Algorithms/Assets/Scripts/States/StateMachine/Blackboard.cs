using UnityEngine;

namespace CMGTSA.FSM
{
    /// <summary>
    /// Shared data container (Blackboard) used by FSM states to access and store relevant information.
    /// The region "For dogs only" contains logic and data specific to dog AI behavior.
    /// </summary>
    public class Blackboard : MonoBehaviour
    {
        public Vector3 targetPosition;           // Target position for alignment or movement
        public float moveSpeed;                  // Movement speed of the entity
        public float rotateSpeed = 180f;         // Rotation speed in degrees per second
        public Transform stateOwnerTransform;    // The transform of the FSM owner
        public float attackInterval = 0.5f;      // Time between attacks
        public float distanceThreshold = 0.2f;   // Distance tolerance for reaching a destination

        #region "For dogs only"
        [SerializeField]
        private bool isDog = true;

        // The target Transform that the dog may chase or attack
        public Transform target;

        // List of waypoints for patrolling
        public Transform[] waypoints;

        // How long to wait at each waypoint
        public float[] waitingTimes;

        // Current waypoint index
        public int waypointIndex = 0;

        // Current wait time at a waypoint
        public float waitingTime;

        // Distance within which the dog can attack
        public float attackRange = 1f;

        // Distance within which the dog will start chasing the target
        public float chaseRange = 2.5f;

        // Movement speed when in normal patrol mode
        [SerializeField]
        private float normalModeSpeed = 1f;

        // Movement speed when in alert mode (after detecting the player)
        [SerializeField]
        private float alertModeSpeed = 2f;

        // Wait time at a waypoint when in alert mode
        public float alertModeWaitingTime = 1f;

        // Subscribe to dog mode change events when the component is enabled.
        private void OnEnable()
        {
            DogModeController.onDogModeChanged += OnModeChanged;
        }

        // Unsubscribe from dog mode change events when the component is disabled.
        private void OnDisable()
        {
            DogModeController.onDogModeChanged -= OnModeChanged;
        }

        // Called when the dog's mode is changed (e.g., from NORMAL to ALERT).
        // Adjusts movement speed and waiting time accordingly.
        private void OnModeChanged(DogMode dogMode)
        {
            if (isDog)
            {
                // If the dog becomes alert, increase speed and set shorter wait time
                if (dogMode == DogMode.ALERT)
                {
                    moveSpeed = alertModeSpeed;
                    waitingTime = alertModeWaitingTime;
                }
                // If the dog returns to normal, use default speed and waypoint-specific wait time
                else
                {
                    moveSpeed = normalModeSpeed;
                    waitingTime = waitingTimes[waypointIndex];
                }
            }
        }

        /// <summary>
        /// Returns a random point near the current waypoint.
        /// Used when dogs are in Alert mode and seeking the player(move to a random target
        /// to try to detect the player).

        public Vector3 GetRandomPointAroundCurrentWaypoint()
        {
            // Generate a random offset in a 2D circle and scale it
            Vector2 randomOffset = UnityEngine.Random.insideUnitCircle.normalized * 2f;

            // Apply the offset to the current waypoint (on the XZ plane)
            return waypoints[waypointIndex].position +
                new Vector3(randomOffset.x, 0f, randomOffset.y);
        }
        #endregion
    }
}