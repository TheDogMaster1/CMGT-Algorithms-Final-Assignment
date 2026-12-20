using System;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField]
    private EnemyData enemyData;
    private Enemy enemy;

    public event Action<Enemy> onEnemyCreated;
    public event Action<Enemy, Transform> onHit;

    public event Action<Transform> onPlayerFound;
    public event Action onPlayerLost;

    void Start()
    {
        enemy = enemyData.CreateEnemy(transform);
        onEnemyCreated?.Invoke(enemy);
    }

    public void GetHit(int damage, Transform playerTransform)
    {
        enemy.currentHP -= damage;
        if (enemy.currentHP < 0)
        {
            enemy.currentHP = 0;
        }
        onHit.Invoke(enemy, playerTransform);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !collision.gameObject.CompareTag("PlayerAttack")) EventBus<PlayerHitEvent>.Publish(new PlayerHitEvent(enemy));
    }
}
