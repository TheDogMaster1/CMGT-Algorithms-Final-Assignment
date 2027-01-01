using CMGTSA.FSM;
using System.Collections.Generic;
using UnityEngine;

public class BossStateController : MonoBehaviour
{
    [SerializeField]
    private BossBlackboard bossBlackboard;
    [SerializeField]
    private List<BossAttackTypes> attackTypes;

    private EnemyController enemyController;
    private AbstractEnemyMovingStrategy movingStrategy;

    private BossEnemyFSM bossFSM;
    private void OnEnable()
    {
        movingStrategy = GetComponent<AbstractEnemyMovingStrategy>();
        enemyController = GetComponent<EnemyController>();
        bossBlackboard.target = FindAnyObjectByType<PlayerController>().transform;

        enemyController.onEnemyCreated += OnBossCreated;
    }

    private void OnDisable()
    {
        enemyController.onEnemyCreated -= OnBossCreated;
    }

    private void OnBossCreated(Enemy enemy)
    {
        if (bossFSM == null)
        {
            bossFSM = new BossEnemyFSM(movingStrategy, ref bossBlackboard, attackTypes, enemy);
        }

        bossFSM.Enter();
    }

    void Update()
    {
        bossFSM.Step();
    }
}
