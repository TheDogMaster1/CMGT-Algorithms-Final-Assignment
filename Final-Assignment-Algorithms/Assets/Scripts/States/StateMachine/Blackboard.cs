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
        public Transform stateOwnerTransform;    // The transform of the FSM owner
        public EnemyAnimationController animationController; // The FSM owner's animationController
        public Rigidbody2D rigidBody; // The FSM owner's rigidbody
        public BoxCollider2D attackHitBox; // the FSM owner's attackHitBox

        // Only getting a debug log from specific enemies
        public bool testlog = false;
        public float attackInterval = 0.5f;      // Time between attacks
        public float distanceThreshold = 0.2f;   // Distance tolerance for reaching a destination

        // The target Transform that the dog may chase or attack
        public Transform target;

        [SerializeField]
        private Vector3 SpawnPoint;

        // Current wait time at a waypoint
        public float waitingTime;

        // Distance within which the dog can attack
        public float attackRange = 1f;

        // Distance within which the dog will start chasing the target
        public float chaseRange = 2.5f;

        [SerializeField]
        private bool debugDraw = false;

        private void Awake()
        {
            SpawnPoint = stateOwnerTransform.position;
        }

        /// <summary>
        /// Returns a random point near the spawnpoint of the enemy;

        public Vector3 GetRandomPointAroundSpawnPoint()
        {
            // Generate a random offset in a 2D circle and scale it
            Vector2 randomOffset = UnityEngine.Random.insideUnitCircle.normalized * 1f;

            // Apply the offset to the current waypoint (on the XZ plane)
            return SpawnPoint +
                new Vector3(randomOffset.x, randomOffset.y, 0);
        }

        private void OnDrawGizmos()
        {
            if (!debugDraw) return;
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(targetPosition, .1f);
            Gizmos.DrawWireSphere(stateOwnerTransform.position, chaseRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(stateOwnerTransform.position, attackRange);
        }
    }
}