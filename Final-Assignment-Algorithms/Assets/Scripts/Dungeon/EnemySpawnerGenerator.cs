using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnerGenerator : DungeonSettings
{
    [SerializeField]
    private EnemyTier[] enemyTiers;
    private DungeonGraphController controller;

    private void Start()
    {
        controller = GetComponent<DungeonGraphController>();
    }

    public void StartGenerateSpawners()
    {
        StartCoroutine(GenerateSpawners());
    }

    private IEnumerator GenerateSpawners()
    {
        var graph = controller.GetRoomGraph();
        var roomlist = graph.ReturnGraphOrderedByBFS();
        Debug.Log("Spawning squares");
        for (int i = 0; i < roomlist.Count; i++)
        {
            Instantiate(enemyTiers[0].enemies[0], new Vector3(roomlist[i].center.x, roomlist[i].center.y, 0), Quaternion.identity);
            yield return Wait();
        }
    }

}

[Serializable]
public class EnemyTier
{
    public GameObject[] enemies;
}
