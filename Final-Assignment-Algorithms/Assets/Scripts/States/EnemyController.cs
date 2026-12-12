using UnityEngine;
using UnityEngine.AI;
using CMGTSA.FSM;


namespace CMGTSA.States
{
    [RequireComponent(typeof(NavMeshAgent))]
    /// <summary>
    /// Controls the enemy by managing its DogFSM and connecting it to animations and VFX.
    /// Handles switching between patrol and seek/attack behaviors,
    /// and updates animation and visual effects accordingly.
    /// </summary>
    public class EnemyController : MonoBehaviour
    {
        [SerializeField]
        private NavMeshAgent navMeshAgent;
        [SerializeField]
        private Animator animator;
        [SerializeField]
        private Blackboard blackboard; // Shared data container (Blackboard) used by FSM states to access and store relevant information.

        [SerializeField]
        private float normalSpeed = 1f; // Movement speed during patrol

        [SerializeField]
        private float seekAndAttackSpeed = 2f; // Movement speed during seek and attack

        private DogFSM dogFSM; // The main FSM controlling dog behavior

        [SerializeField]
        private DogVFXController dogVFXController; // Controls color changes of the VFX circle

        // Initializes the DogFSM and subscribes to its events for animations and VFX.
        private void OnEnable()
        {
            // Ensure navMeshAgent is assigned
            if (navMeshAgent == null)
                navMeshAgent = GetComponent<NavMeshAgent>();

            // Initialize DogFSM if not already created
            if (dogFSM == null)
            {
                dogFSM = new DogFSM(navMeshAgent, blackboard);
            }

            // Subscribe to PatrolFSM events to control animations and VFX
            dogFSM.patrolFSM.onEnter += SetNormalColor;
            dogFSM.patrolFSM.onStartMoving += PlayWalkingAnimation;
            dogFSM.patrolFSM.onStartIdling += PlayIdlingAnimation;

            // Subscribe to SeekAndAttackFSM events to control animations and VFX
            dogFSM.seekAndAttackFSM.onEnter += SetAlertColor; ;
            dogFSM.seekAndAttackFSM.onStartMoving += PlayRunAnimation;
            dogFSM.seekAndAttackFSM.onStartIdling += PlayIdlingAnimation;
            dogFSM.seekAndAttackFSM.onStartAttacking += SetAttackColor;
            dogFSM.seekAndAttackFSM.onStartIdling += SetAlertColor;

            // Start the FSM
            dogFSM.Enter();
        }

        // Called when the component is disabled.
        // Unsubscribes all previously subscribed events to avoid memory leaks or unintended behavior.
        private void OnDisable()
        {
            dogFSM.patrolFSM.onEnter -= SetNormalColor;
            dogFSM.patrolFSM.onStartMoving -= PlayWalkingAnimation;
            dogFSM.patrolFSM.onStartIdling -= PlayIdlingAnimation;

            dogFSM.seekAndAttackFSM.onEnter -= SetAlertColor;
            dogFSM.seekAndAttackFSM.onStartMoving -= PlayRunAnimation;
            dogFSM.seekAndAttackFSM.onStartIdling -= PlayIdlingAnimation;
            dogFSM.seekAndAttackFSM.onStartAttacking -= SetAttackColor;
            dogFSM.seekAndAttackFSM.onStartIdling -= SetAlertColor;
        }

        /// Advances the DogFSM every frame.
        void Update()
        {
            dogFSM.Step();
        }

        private void PlayWalkingAnimation()
        {
            animator.Play("Walk");
        }

        private void PlayIdlingAnimation()
        {
            animator.Play("Idle");
        }

        private void PlayRunAnimation()
        {
            animator.Play("Run");
        }

        private void SetNormalColor()
        {
            dogVFXController.SetNormalColor();
        }

        private void SetAlertColor()
        {
            dogVFXController.SetAlertColor();
        }

        private void SetAttackColor()
        {
            dogVFXController.SetAttackColor();
        }
    }
}