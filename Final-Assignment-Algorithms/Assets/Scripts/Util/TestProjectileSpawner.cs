using UnityEngine;

public class TestProjectileSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject projectilePrefab;
    [SerializeField]
    private Transform target;
    [SerializeField]
    private Vector3 spawnPoint;
    [SerializeField]
    private float speed;

    public void SpawnProjectile()
    {
        GameObject spawnedProjectile = GameObject.Instantiate(projectilePrefab, spawnPoint, Quaternion.identity);
        Projectile projectile = spawnedProjectile.GetComponent<Projectile>();
        projectile.Init(target, speed, 0);
    }
}
