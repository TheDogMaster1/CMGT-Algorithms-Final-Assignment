using UnityEngine;

namespace CMGTSA.FSM
{
    public abstract class AbstractBossFSM : FSM
    {
        protected BossBlackboard bossBlackboard;
        protected IdleState idleState;
        protected bool exit = false;

        public override void Enter()
        {
            base.Enter();
            exit = false;
        }

        public bool IdleStateExit()
        {
            return exit;
        }

        protected void SetExitTrue()
        {
            exit = true;
        }
    }
}
