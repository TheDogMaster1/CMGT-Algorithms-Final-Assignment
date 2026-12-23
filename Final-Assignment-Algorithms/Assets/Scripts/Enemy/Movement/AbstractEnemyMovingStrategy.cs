using System;
using System.Collections;
using UnityEngine;

public abstract class AbstractEnemyMovingStrategy : EnemyObserver
{
    protected Enemy enemy;
    [SerializeField]
    protected Rigidbody2D rb;
    public Action<Vector2> onMove;
    protected override void OnEnemyCreated(Enemy pEnemy) 
    {
        enemy = pEnemy;
        rb = GetComponent<Rigidbody2D>();
    }
    public abstract void MoveToStaticTarget(Vector3 target);
    public abstract void MoveToMovingTarget(Transform target);
    public abstract void PlayerLost();

    protected override void OnGameOver()
    {
        enemy.speed = 0;
    }
}
