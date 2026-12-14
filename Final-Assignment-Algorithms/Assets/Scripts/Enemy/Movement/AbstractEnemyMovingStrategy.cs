using System;
using System.Collections;
using UnityEngine;

public abstract class AbstractEnemyMovingStrategy : MonoBehaviour
{
    [SerializeField]
    EnemyController enemyController;
    protected Enemy enemy;
    [SerializeField]
    protected Rigidbody2D rb;
    public Action<Vector2> onMove;

    protected bool isIdle = true;
    protected void OnEnemyCreated(Enemy pEnemy) 
    {
        enemy = pEnemy;
        rb = GetComponent<Rigidbody2D>();
    }

    protected abstract void OnEnemyHit(Enemy enemy, Transform playerTransform);
    public abstract void MoveToStaticTarget(Vector3 target);
    public abstract void MoveToMovingTarget(Transform target);
    public abstract void PlayerLost();

    public void SetIdle(bool pIsIdle)
    {
        isIdle = pIsIdle;
    }

    private void OnEnable()
    {
        enemyController.onEnemyCreated += OnEnemyCreated;
        enemyController.onHit += OnEnemyHit;
        enemyController.onPlayerFound += MoveToMovingTarget;
        enemyController.onPlayerLost += PlayerLost;
    }

    private void OnDisable()
    {
        enemyController.onEnemyCreated -= OnEnemyCreated;
        enemyController.onHit -= OnEnemyHit;
        enemyController.onPlayerFound -= MoveToMovingTarget;
        enemyController.onPlayerLost -= PlayerLost;
    }
}
