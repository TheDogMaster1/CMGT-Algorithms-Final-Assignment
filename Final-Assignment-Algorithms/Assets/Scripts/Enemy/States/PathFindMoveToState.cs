using UnityEngine;
using UnityEngine.AI;

namespace CMGTSA.FSM
{
    public class PathFindMoveToState : State
    {
        private bool followMovingTarget;

        public PathFindMoveToState(Blackboard pBlackboard, bool pFollowMovingTarget = false)
        {
            blackboard = pBlackboard;
            followMovingTarget = pFollowMovingTarget;
        }
    }
}
