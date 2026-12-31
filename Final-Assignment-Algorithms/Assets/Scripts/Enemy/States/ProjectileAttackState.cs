using UnityEngine;

namespace CMGTSA.FSM
{
    public class ProjectileAttackState : AbstractBossAttackState
    {
        private GameObject projectilePrefab;
        private GameObject spawnedprojectilePrefab;

        private Transform transform;
        private Transform target;

        private Enemy enemy;
        private bool attacked = false;

        private float attackStartTime;

        public ProjectileAttackState(BossBlackBoard pBlackboard, Transform pTarget, Enemy pEnemy)
        {
            bossBlackboard = pBlackboard;
            projectilePrefab = pBlackboard.projectilePrefab;
            transform = pBlackboard.stateOwnerTransform;
            target = pTarget;
            enemy = pEnemy;
        }

        public override void Enter()
        {
            base.Enter();
            attackStartTime = Time.time;
            attacked = false;
        }

        public override void Step()
        {
            base.Step();
            if (!attacked && Time.time > attackStartTime + bossBlackboard.projectileAttackTime)
            {
                spawnedprojectilePrefab = GameObject.Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                Projectile projectile = spawnedprojectilePrefab.GetComponent<Projectile>();
                projectile.Init(target, bossBlackboard.projectileSpeed, enemy.DamageData.damage);
                attacked = true;
            }
        }


        public bool AttackFinished()
        {
            return spawnedprojectilePrefab == null;
        }
    }
}
