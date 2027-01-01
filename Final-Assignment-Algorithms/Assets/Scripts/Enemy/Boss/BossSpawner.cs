using UnityEngine;

public class BossSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject bossPrefab;
    [SerializeField]
    private BoxCollider2D spawnHitBox;

    public void SetSpawnHitBox(Vector2 size)
    {
        spawnHitBox.size = size;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Instantiate(bossPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
