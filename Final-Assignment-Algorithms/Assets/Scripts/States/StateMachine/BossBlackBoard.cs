using UnityEngine;

namespace CMGTSA.FSM {
    public class BossBlackboard : Blackboard
    {
        //distance within the Boss can hurt the player
        public float aoEAttackDistance;

        //the time when the actual attack happens in the animation.
        public float aoEAttackTime;

        //duration of the attack animation
        public float aoEAnimationDuration;

        public GameObject projectilePrefab;

        public float projectileAttackTime;

        public float projectileAnimationDuration;
    }
}
