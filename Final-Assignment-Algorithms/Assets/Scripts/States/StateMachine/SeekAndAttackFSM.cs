using System;
using UnityEngine;
using UnityEngine.AI;

namespace CMGTSA.FSM
{
    /// <summary>
    /// FSM that controls enemy behavior when in ALERT mode.
    /// The enemy will chase, align to, attack, or seek the target depending on proximity and visibility.
    /// </summary>
    public class SeekAndAttackFSM : FSM
    {
        // FSM states
        private MoveToState chaseState;                         // Actively chase the player
        private AlignToState alignToTargetState;                // Rotate to face the player before attacking
        private AttackState attackState;                        // Attack
        private MoveToState seekState;                          // Move to a random seek position if player is lost
        private IdleState seekIdleState;                        // Wait briefly before seeking again
        private AlignToState alignToNextSeekPositionState;      // Align before moving to the next random seek position

        // Events for triggering animation or VFX
        public Action onStartMoving;
        public Action onStartIdling;
        public Action onStartAttacking;

        private Transform transform;  // Dog transform
        private Transform target;     // Player transform

        /// <summary>
        /// Initializes the SeekAndAttack FSM and sets up all states and transitions.
        /// </summary>
        public SeekAndAttackFSM(NavMeshAgent navMeshAgent, ref Blackboard pBlackboard)
        {
            transform = pBlackboard.stateOwnerTransform;
            target = pBlackboard.target;
            blackboard = pBlackboard;

            // Create FSM states
            chaseState = new MoveToState(navMeshAgent, blackboard, true);
            alignToTargetState = new AlignToState(transform, blackboard, true);
            attackState = new AttackState(transform, target, blackboard);
            seekState = new MoveToState(navMeshAgent, blackboard);
            seekIdleState = new IdleState(blackboard);
            alignToNextSeekPositionState = new AlignToState(transform, blackboard);

            // --- Transitions setup ---
            // While aligning to the target:
            // 1. if attack target is found, and the dog is aligned with the target, transition to attack state.
            // 2. if attack target is lost, transition to chase state.
            alignToTargetState.transitions.Add(new Transition(() =>
            {
                return AttackTargetFound() && alignToTargetState.AlignedWithTarget();
            }, attackState));
            alignToTargetState.transitions.Add(new Transition(AttackTargetLost, chaseState));

            // todo: Add the remaining transitions between states per the provided states diagram
            // Go back to alignment after attacking
            attackState.transitions.Add(new Transition(attackState.FinishedAttacking, alignToTargetState));
            chaseState.transitions.Add(new Transition(ChaseTargetLost, seekIdleState));
            chaseState.transitions.Add(new Transition(AttackTargetFound, alignToTargetState));

            seekIdleState.transitions.Add(new Transition(ChaseTargetFound, chaseState));
            seekIdleState.transitions.Add(new Transition(seekIdleState.IdleTimeReached, alignToNextSeekPositionState));

            alignToNextSeekPositionState.transitions.Add(new Transition(ChaseTargetFound, chaseState));
            alignToNextSeekPositionState.transitions.Add(new Transition(alignToNextSeekPositionState.AlignedWithTarget, seekState));

            seekState.transitions.Add(new Transition(ChaseTargetFound, chaseState));
            seekState.transitions.Add(new Transition(seekState.TargetReached, seekIdleState));

            // Set random position around waypoint when entering seek alignment state
            alignToNextSeekPositionState.onEnter += SetNextSeekPosition;

            // Animation/VFX event hooks
            alignToNextSeekPositionState.onEnter += () => { onStartIdling?.Invoke(); };
            seekState.onEnter += () => { onStartMoving?.Invoke(); };
            alignToTargetState.onEnter += () => { onStartIdling?.Invoke(); };
            chaseState.onEnter += () => { onStartMoving?.Invoke(); };
            seekIdleState.onEnter += () => { onStartIdling?.Invoke(); };
            alignToTargetState.onEnter += () => { onStartAttacking?.Invoke(); };
            alignToNextSeekPositionState.onEnter += () => { onStartIdling?.Invoke(); };
        }

        // Starts the FSM in chase mode.
        public override void Enter()
        {
            base.Enter();
            currentState = chaseState;
            currentState.Enter();
        }

        // Sets a new random target position around the current waypoint for seeking.
        private void SetNextSeekPosition()
        {
            blackboard.targetPosition = blackboard.GetRandomPointAroundCurrentWaypoint();
        }

        // ---------- Helper Conditions for Transitions ----------

        // Returns true if the player is in chase range and not hidden.
        private bool ChaseTargetFound()
        {
            return Vector3.Distance(transform.position, target.position) <= blackboard.chaseRange && !PlayerController.hidden;
        }

        // Returns true if the player is too far to chase or is hidden.
        private bool ChaseTargetLost()
        {
            return Vector3.Distance(transform.position, target.position) > blackboard.chaseRange || PlayerController.hidden;
        }

        // Returns true if the player is close enough to attack and is visible.
        private bool AttackTargetFound()
        {
            return Vector3.Distance(transform.position, target.position) <= blackboard.attackRange && !PlayerController.hidden;
        }

        // Returns true if the player moved out of attack range or became hidden.
        private bool AttackTargetLost()
        {
            return Vector3.Distance(transform.position, target.position) > blackboard.attackRange || PlayerController.hidden;
        }
    }
}