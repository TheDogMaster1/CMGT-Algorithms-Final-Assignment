using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemySpawnerGenerator : DungeonSettings
{
    [SerializeField]
    private EnemyTier[] enemyTiers;
    private DungeonGenerator dungeonGenerator;
    private DungeonGraphController graphController;
    [SerializeField]
    private List<RectInt> roomList;
    private void Start()
    {
        dungeonGenerator = GetComponent<DungeonGenerator>();
        graphController = GetComponent<DungeonGraphController>();
    }

    public void StartGenerateSpawners()
    {
        StartCoroutine(GenerateSpawners());
    }

    private void Update()
    {
        for (int i = 0; i < roomList.Count; i++)
        {
            AlgorithmsUtils.DebugRectInt(roomList[i], Color.white);
        }
    }

    private IEnumerator GenerateSpawners()
    {
        if (enemyTiers.Length == 0)
        {
            Debug.Log("No enemy tiers, so won't spawn any enemies");
            yield break;
        }
        var graph = graphController.GetRoomGraph();
        var doneRoomList = dungeonGenerator.GetDoneRooms();
        roomList = graph.ReturnGraphOrderedByBFS(doneRoomList);
        int currentTier = 1;
        Debug.Log("Spawning squares");
        for (int i = 0; i < roomList.Count; i++)
        {
            if (i == 0 || i == roomList.Count - 1) continue;
                Debug.Log($"i = {i}\nnext tier should be at {roomList.Count / enemyTiers.Length * currentTier}");
            if (currentTier != enemyTiers.Length && i == roomList.Count / enemyTiers.Length * currentTier)
            {
                currentTier++;
            }
            int spawnAmmount = Random.Range(enemyTiers[currentTier - 1].minSpawnAmmount, enemyTiers[currentTier - 1].maxSpawnAmmount + 1);
            for (int j = 0; j < spawnAmmount; j++)
            {
                int xSpawnPos = Random.Range(roomList[i].x + 3, roomList[i].x + roomList[i].width - 3);
                int ySpawnPos = Random.Range(roomList[i].y + 3, roomList[i].y + roomList[i].height - 3);
                Vector3 spawnPoint = new Vector3(xSpawnPos, ySpawnPos, 0);
                //Vector3 spawnPoint = new Vector3(roomlist[i].center.x, roomlist[i].center.y, 0);
                int enemyToSpawnInt = Random.Range(0, enemyTiers[currentTier - 1].enemies.Length);
                Instantiate(enemyTiers[currentTier - 1].enemies[enemyToSpawnInt], spawnPoint, Quaternion.identity);
            yield return Wait();
            }
        }
    }

}

[Serializable]
public class EnemyTier
{
    public GameObject[] enemies;
    public int minSpawnAmmount;
    public int maxSpawnAmmount;
}
