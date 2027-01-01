using System;
using UnityEngine;

namespace CMGTSA.FSM
{
    public abstract class AbstractBossAttackState : State
    {
        protected BossBlackboard bossBlackboard;

        public static Action<string> onAttackStart;
    }
}
