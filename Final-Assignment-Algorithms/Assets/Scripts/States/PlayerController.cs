using UnityEngine;
using UnityEngine.AI;

namespace CMGTSA.FSM
{
    /// <summary>
    /// Controls the player character using a finite state machine (CatFSM).
    /// Handles movement input via mouse clicks, animation state changes,
    /// and entering/exiting hiding zones.
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        // Static flag to indicate whether the player is currently hidden
        // Used as a condition for certain transitions
        public static bool hidden = false;
        [SerializeField]
        private NavMeshAgent navMeshAgent;
        [SerializeField]
        private GameObject visual;// Player's visual representation (for hiding effect)
        [SerializeField]
        private Blackboard blackboard; //Shared data container used by states to access and store relevant information.

        [SerializeField]
        private ParticleSystem targetVFX;// Visual feedback when the player clicks on a target location

        private CatFSM catFSM;// FSM managing the player's states

        [SerializeField]
        private LayerMask groundLayer;// LayerMask to define what is considered "ground" for movement clicks

        [SerializeField]
        private Animator animator;

        // Initializes the FSM and subscribes to animation events.
        // Subscribe to FSM events to control animations
        private void OnEnable()
        {
            if (catFSM == null)
            {
                catFSM = new CatFSM(transform, navMeshAgent, visual, blackboard);
            }
            catFSM.onStartMoving += PlayWalkingAnimation;
            catFSM.onStartIdling += PlayIdlingAnimation;
        }

        // Unsubscribes from FSM animation events.
        private void OnDisable()
        {
            catFSM.onStartMoving -= PlayWalkingAnimation;
            catFSM.onStartIdling -= PlayIdlingAnimation;
        }


        void Update()
        {
            if (Input.GetMouseButtonUp(0))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, 100f, groundLayer))
                {
                    NavMeshHit navMeshHit;
                    if (NavMesh.SamplePosition(hit.point, out navMeshHit, 0.3f, NavMesh.AllAreas))
                    {
                        // Set new target position in the blackboard
                        blackboard.targetPosition = hit.point;

                        // Move target VFX to clicked position and play it
                        targetVFX.transform.position = new Vector3(hit.point.x, 0.01f, hit.point.z);
                        targetVFX.Play();
                    }
                }
            }
            // Advance the FSM logic each frame
            catFSM.Step();
        }

        // Triggered when the player enters a collider tagged "Hide".
        // Sets the player as hidden (used by the FSM to enter hide state).
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Hide"))
            {
                hidden = true;
            }
        }

        // Triggered when the player exits a collider tagged "Hide".
        // Sets the player as no longer hidden.
        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Hide"))
            {
                hidden = false;
            }
        }

        private void PlayWalkingAnimation()
        {
            animator.Play("Run");
        }

        private void PlayIdlingAnimation()
        {
            animator.Play("Idle");
        }
    }
}
