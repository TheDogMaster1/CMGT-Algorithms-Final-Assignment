using System;
using UnityEngine;
using UnityEngine.AI;

namespace CMGTSA.FSM
{
    /// <summary>
    /// FSM for cat(player) behaviours.
    /// </summary>
    public class CatFSM : FSM
    {
        // FSM states for the cat behavior
        private MoveToState moveToState;
        private IdleState idleState;
        private HideState hideState;

        // Optional callbacks triggered when entering certain states
        public Action onStartMoving;
        public Action onStartIdling;

        /// <summary>
        /// Constructs the FSM for a cat entity.
        /// Sets up the states and the transitions between them.
        /// </summary>
        /// <param name="transform">Transform of the cat.</param>
        /// <param name="navMeshAgent">NavMeshAgent used for pathfinding.</param>
        /// <param name="visual">GameObject used to represent the cat.</param>
        /// <param name="pBlackboard">Shared data container used by states to access and store relevant information.</param>
        public CatFSM(Transform transform, NavMeshAgent navMeshAgent, GameObject visual, Blackboard pBlackboard)
        {
            // Assign the shared data container
            blackboard = pBlackboard;

            // Initialize all states with necessary dependencies
            moveToState = new MoveToState(navMeshAgent, blackboard);
            idleState = new IdleState(blackboard);
            hideState = new HideState(visual);

            // --- Transitions setup ---

            // While moving:
            // 1. If left mouse button is released, transition to MoveToState with a new target position
            //    PlayerController will set a new target position in blackboard.
            // 2. If target is reached, transition to IdleState
            moveToState.transitions.Add(new Transition(() => Input.GetMouseButtonUp(0), moveToState));
            moveToState.transitions.Add(new Transition(moveToState.TargetReached, idleState));

            // While idling:
            // 1. If left mouse button is released, transition to MoveToState
            // 2. todo: Add a transition to idleState so that if the player is hidden(PlayerController.hidden == true),
            // transition to HideState
            idleState.transitions.Add(new Transition(() => Input.GetMouseButtonUp(0), moveToState));
            idleState.transitions.Add(new Transition(() => PlayerController.hidden == true, hideState));

            //todo: add a transition to hideState so that if left mouse button is released,
            //(come out of hiding and)transition to MoveToState
            hideState.transitions.Add(new Transition(() => Input.GetMouseButtonUp(0), moveToState));

            // --- State entry callbacks ---
            // These actions can be used for playing animations, sounds, etc.
            moveToState.onEnter += StartMoving;
            idleState.onEnter += StartIdling;

            // Set initial state and enter it
            currentState = idleState;
            idleState.Enter();
        }

        // Called when the cat enters the MoveToState.
        // Triggers the onStartMoving event if any listeners are attached.
        private void StartMoving()
        {
            onStartMoving?.Invoke();
        }

        // Called when the cat enters the IdleState.
        // Triggers the onStartIdling event if any listeners are attached
        private void StartIdling()
        {
            onStartIdling?.Invoke();
        }
    }
}