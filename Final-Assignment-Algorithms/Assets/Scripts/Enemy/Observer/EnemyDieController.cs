using UnityEngine;

public class EnemyDieController : EnemyObserver
{
    private bool isDead = false;
    [SerializeField]
    private EnemyItemDropper dropper;
    protected override void OnEnemyCreated(Enemy enemy)
    {
        //nothing for now
    }

    protected override void OnEnemyHit(Enemy enemy, Transform playerTransform)
    {
        if (!isDead)
        {
            if (enemy.currentHP <= 0)
            {
                EventBus<EnemyDieEvent>.Publish(new EnemyDieEvent(enemy));
                isDead = true;
                dropper.DropItems(enemy);
                Destroy(gameObject);

            }
        }
    }

    protected override void OnGameOver()
    {
        //nothing needed
    }
}
