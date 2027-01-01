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
    //private GameObject spawnedProjectile;

    public void SpawnProjectile()
    {
        var spawnedProjectile = GameObject.Instantiate(projectilePrefab, spawnPoint, Quaternion.identity);
        Projectile projectile = spawnedProjectile.GetComponent<Projectile>();
        projectile.Init(target, 0);
    }

    private void Update()
    {
        //if (spawnedProjectile == null)
        //{
        //    Debug.Log("either not spawned or it is destroyed");
        //}
        //SpawnProjectile();
    }
}
