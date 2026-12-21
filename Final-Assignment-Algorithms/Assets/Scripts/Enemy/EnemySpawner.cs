using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject enemyPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (enemyPrefab != null)
        {
            Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        }
    }

    public void SpawnEnemy(GameObject pEnemyPrefab)
    {
        Instantiate(pEnemyPrefab, transform.position, Quaternion.identity);
    }
}
