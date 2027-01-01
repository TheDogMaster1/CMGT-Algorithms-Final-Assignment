using System.Collections.Generic;
using UnityEngine;

namespace CMGTSA.FSM
{
    public class BossEnemyFSM : AbstractBossFSM
    {
        private List<AbstractBossFSM> attackFSMs;

        private AbstractEnemyMovingStrategy movingStrategy;

        private Enemy enemy;

        public BossEnemyFSM(AbstractEnemyMovingStrategy pMovingStrategy, ref BossBlackboard pBlackBoard, List<BossAttackTypes> bossAttacks, Enemy pEnemy)
        {
            movingStrategy = pMovingStrategy;
            bossBlackboard = pBlackBoard;
            attackFSMs = new();
            enemy = pEnemy;

            idleState = new IdleState(bossBlackboard);

            for (int i = 0; i < bossAttacks.Count; i++)
            {
                switch (bossAttacks[i])
                {
                    case BossAttackTypes.Aoe:
                        AoEAttackFSM aoEAttackFSM = new AoEAttackFSM(bossBlackboard, movingStrategy, enemy);
                        attackFSMs.Add(aoEAttackFSM);
                        break;
                    case BossAttackTypes.projectile:
                        attackFSMs.Add(new ProjectileAttackFSM(bossBlackboard, movingStrategy, enemy));
                        break;
                    case BossAttackTypes.basic:
                        Debug.Log("aaaaaaaaaaaaaaaaa");
                        break;
                }
            }

            for (int i = 0; i < attackFSMs.Count; i++)
            {
                if (i < attackFSMs.Count - 1)
                {
                    attackFSMs[i].transitions.Add(new Transition(attackFSMs[i].IdleStateExit, attackFSMs[i + 1]));
                }
                else
                {
                    attackFSMs[i].transitions.Add(new Transition(attackFSMs[i].IdleStateExit, attackFSMs[0]));
                }
            }

            idleState.transitions.Add(new Transition(idleState.IdleTimeReached, attackFSMs[0]));
        }
        public override void Enter()
        {
            base.Enter();
            currentState = idleState;
            currentState.Enter();
        }
    }
}