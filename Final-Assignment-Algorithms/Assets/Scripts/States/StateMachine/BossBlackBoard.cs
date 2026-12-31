using UnityEngine;

namespace CMGTSA.FSM {
    public class BossBlackBoard : Blackboard
    {
        //distance within the Boss can hurt the player
        public float aoEAttackDistance;

        //the time when the actual attack happens in the animation.
        public float aoEAttackTime;

        //AoEAttack Duration
        public float aoEAttackDuration;

        public GameObject projectilePrefab;

        public float projectileAttackTime;

        public float projectileSpeed;
    }
}
