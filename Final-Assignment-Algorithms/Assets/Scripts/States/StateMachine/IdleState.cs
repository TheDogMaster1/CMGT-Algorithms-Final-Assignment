using UnityEngine;

namespace CMGTSA.FSM
{
    /// <summary>
    /// A state that idles for a certain period of time.
    /// </summary>
    public class IdleState : State
    {
        private float startTime;

        public IdleState(Blackboard pBlackboard)
        {
            blackboard = pBlackboard;
        }

        public override void Enter()
        {
            base.Enter();
            startTime = Time.time;
        }

        public bool IdleTimeReached()
        {
            return Time.time > startTime + blackboard.waitingTime;
        }
    }
}
