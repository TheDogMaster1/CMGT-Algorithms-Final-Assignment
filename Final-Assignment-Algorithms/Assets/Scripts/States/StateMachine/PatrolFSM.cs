namespace CMGTSA.FSM
{
    using System;
    using UnityEngine.AI;

    /// <summary>
    /// PatrolFSM controls patrolling behavior for dogs in Normal mode.
    /// The FSM cycles through waypoints, idles, aligns to the next direction, then moves again.
    /// </summary>
    public class PatrolFSM : FSM
    {
        // FSM states
        private MoveToState moveToState;
        private AlignToState alignToState;
        private IdleState idleState;

        // Events for triggering animation or VFX
        public Action onStartMoving;
        public Action onStartIdling;

        /// <summary>
        /// Initializes the PatrolFSM and its states with transitions between them.
        /// </summary>
        /// <param name="navMeshAgent">The NavMeshAgent controlling movement.</param>
        /// <param name="pBlackboard">Shared data container used by states to access and store relevant information.</param>
        public PatrolFSM(NavMeshAgent navMeshAgent, Blackboard pBlackboard)
        {
            blackboard = pBlackboard;

            // Create FSM states
            moveToState = new MoveToState(navMeshAgent, blackboard);
            idleState = new IdleState(blackboard);
            alignToState = new AlignToState(blackboard.stateOwnerTransform, blackboard);

            // --- Transitions setup ---
            // todo: Add transitions between states per the provided states diagram
            idleState.transitions.Add(new Transition(idleState.IdleTimeReached, alignToState));
            alignToState.transitions.Add(new Transition(alignToState.AlignedWithTarget, moveToState));
            moveToState.transitions.Add(new Transition(moveToState.TargetReached, idleState));

            // Set initial waypoint target and waiting time
            blackboard.targetPosition = blackboard.waypoints[0].position;
            blackboard.waitingTime = blackboard.waitingTimes[0];

            // Hook up animation/VFX events
            moveToState.onEnter += StartMoving;
            idleState.onEnter += StartIdling;

            // After movement completes, set the next waypoint
            moveToState.onExit += StopMoving;
        }

        /// <summary>
        /// Called when this FSM becomes active.
        /// Starts with the MoveToState.
        /// </summary>
        public override void Enter()
        {
            base.Enter();
            currentState = moveToState;
            currentState.Enter();
        }

        /// <summary>
        /// Called when movement starts. Triggers external listeners (e.g., animations).
        /// </summary>
        private void StartMoving()
        {
            onStartMoving?.Invoke();
        }

        /// <summary>
        /// Called when idling starts. Triggers external listeners (e.g., animations).
        /// </summary>
        private void StartIdling()
        {
            onStartIdling?.Invoke();
        }

        /// <summary>
        /// Called after finishing movement.
        /// Advances the waypoint index and updates the blackboard with new target and wait time.
        /// </summary>
        public void StopMoving()
        {
            // Loop through the waypoint array
            if (blackboard.waypointIndex < blackboard.waypoints.Length - 1)
            {
                blackboard.waypointIndex++;
            }
            else
            {
                blackboard.waypointIndex = 0;
            }

            // Update blackboard with new target and wait time
            blackboard.targetPosition = blackboard.waypoints[blackboard.waypointIndex].position;
            blackboard.waitingTime = blackboard.waitingTimes[blackboard.waypointIndex];
        }
    }
}
