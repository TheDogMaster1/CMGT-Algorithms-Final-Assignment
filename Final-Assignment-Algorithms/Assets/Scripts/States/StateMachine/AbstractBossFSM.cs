using UnityEngine;

namespace CMGTSA.FSM
{
    public abstract class AbstractBossFSM : FSM
    {
        protected BossBlackBoard bossBlackboard;
        protected IdleState idleState;

        public bool IdleStateExit()
        {
            return idleState.IdleTimeReached();
        }
    }
}
