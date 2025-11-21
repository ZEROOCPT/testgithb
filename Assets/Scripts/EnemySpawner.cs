using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Tilemaps;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject enemyPrefab;
    public int baseEnemies = 3;
    public int enemiesPerLevel = 2;
    public int spawnSafeRadius = 2;

    private List<GameObject> spawnedEnemies = new List<GameObject>();

    public void OnLevelUp(int level)
    {
        DestroyAllEnemies();

        LevelGenerator lg = FindObjectOfType<LevelGenerator>();
        if (lg == null) return;

        var floor = lg.latestFloorPositions;
        var start = lg.latestStartPosition;
        Tilemap tilemap = lg.GetFloorTilemap();

        if (floor == null || floor.Count == 0 || tilemap == null) return;

        int target = Mathf.Max(1, baseEnemies + (level - 1) * enemiesPerLevel);

        List<Vector2Int> spawnList = floor.ToList();

        for (int x = -spawnSafeRadius; x <= spawnSafeRadius; x++)
            for (int y = -spawnSafeRadius; y <= spawnSafeRadius; y++)
                spawnList.Remove(start + new Vector2Int(x, y));

        target = Mathf.Min(target, spawnList.Count);

        for (int i = 0; i < target; i++)
        {
            int idx = Random.Range(0, spawnList.Count);
            Vector2Int tile = spawnList[idx];
            spawnList.RemoveAt(idx);

            Vector3 world = tilemap.CellToWorld((Vector3Int)tile) + new Vector3(0.5f, 0.5f, 0);
            GameObject go = Instantiate(enemyPrefab, world, Quaternion.identity);
            spawnedEnemies.Add(go);
        }
    }

    public void DestroyAllEnemies()
    {
        foreach (var e in spawnedEnemies)
            if (e != null) Destroy(e);

        spawnedEnemies.Clear();
    }
}
