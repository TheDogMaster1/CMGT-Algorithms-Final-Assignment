using UnityEngine;
using UnityEngine.AI;

namespace CMGTSA.FSM
{
    /// <summary>
    /// A high-level finite state machine that controls a dog's behavior.
    /// It switches between two sub-state machines: patrolling and seeking/attacking,
    /// based on the current dog mode (NORMAL or ALERT).
    /// </summary>
    public class DogFSM : FSM
    {
        // Sub-FSM for patrolling behavior
        public PatrolFSM patrolFSM;

        // Sub-FSM for seeking and attacking a target
        public SeekAndAttackFSM seekAndAttackFSM;

        /// <summary>
        /// Constructor that initializes the sub-state machines and sets up transitions.
        /// </summary>
        /// <param name="navMeshAgent">The NavMeshAgent used for movement.</param>
        /// <param name="blackboard">Shared data container used by states to access and store relevant information.</param>
        public DogFSM(NavMeshAgent navMeshAgent, Blackboard blackboard)
        {
            // Initialize patrol and attack sub-state machines
            patrolFSM = new PatrolFSM(navMeshAgent, blackboard);
            seekAndAttackFSM = new SeekAndAttackFSM(navMeshAgent, ref blackboard);

            // Transition from patrol to seek-and-attack when the dog enters ALERT mode
            patrolFSM.transitions.Add(new Transition(() => DogModeController.dogMode == DogMode.ALERT, seekAndAttackFSM));

            // Transition from seek-and-attack to patrol when the dog returns to NORMAL mode
            seekAndAttackFSM.transitions.Add(new Transition(() => DogModeController.dogMode == DogMode.NORMAL, patrolFSM));

            // Start in patrol mode by default
            currentState = patrolFSM;
        }

        // Called when this FSM becomes active. Triggers the Enter method on the current sub-FSM.
        public override void Enter()
        {
            base.Enter();
            currentState.Enter();
        }
    }
}
