using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class LevelGenerator : MonoBehaviour
{
    [Header("Links")]
    public EnemySpawner enemySpawner;              // tetap boleh ada reference (opsional)
    public CollectibleSpawner collectibleSpawner;

    [Header("Prefabs & Tiles")]
    public GameObject gridPrefab;
    public Tile floorTile;
    public Tile wallTile;

    private Tilemap floorTilemap;
    private Tilemap wallTilemap;

    [Header("Base Settings")]
    public int baseWalkSteps = 200;
    public int baseMinFloorTiles = 120;
    public int baseStampSize = 0;

    [Header("Scaled Settings (Debug)")]
    public int walkSteps;
    public int minFloorTiles;
    public int stampSize;

    public Vector2Int latestStartPosition;
    public HashSet<Vector2Int> latestFloorPositions = new HashSet<Vector2Int>();

    private Vector2Int startOffset = Vector2Int.zero;

    // Scaling per level
    public void ScaleMapForLevel(int level)
    {
        walkSteps = baseWalkSteps + (level * 80);
        minFloorTiles = baseMinFloorTiles + (level * 40);
        stampSize = baseStampSize + Mathf.FloorToInt(level / 4f);
        startOffset = new Vector2Int(level * 2, level * 2);

        Debug.Log($"[LEVEL GEN] Level {level} scaled → steps={walkSteps}, minTiles={minFloorTiles}, stamp={stampSize}");
    }

    // Main generator
    public void GenerateLevelWithRetries()
    {
        int attempts = 0;

        while (attempts < 50)
        {
            // Destroy previous grid instance if exists
            if (floorTilemap != null)
                Destroy(floorTilemap.transform.parent.gameObject);

            GameObject gridInstance = Instantiate(gridPrefab, Vector3.zero, Quaternion.identity);

            floorTilemap = gridInstance.transform.Find("Floor")?.GetComponent<Tilemap>();
            wallTilemap = gridInstance.transform.Find("Wall")?.GetComponent<Tilemap>();

            if (floorTilemap == null || wallTilemap == null)
            {
                Debug.LogError("Grid prefab must have child Tilemaps named 'Floor' and 'Wall'!");
                return;
            }

            // Generate floor, walls
            HashSet<Vector2Int> floor = GenerateFloor();
            latestFloorPositions = floor;
            GenerateWalls(floor);

            if (floor.Count >= minFloorTiles)
            {
                // choose a safe start tile (floor)
                latestStartPosition = PickSafeStartTile(floor);

                // spawn collectibles (pass floor tilemap so world pos can be computed)
                collectibleSpawner?.SpawnCollectibles(floor, latestStartPosition, floorTilemap);

                // IMPORTANT: jangan spawn musuh di sini.
                // LevelManager akan memanggil enemySpawner.OnLevelUp(currentLevel) setelah GenerateLevelWithRetries()
                // sehingga spawn musuh dikelola oleh LevelManager (dengan informasi level).
                // Jika kamu ingin LevelGenerator spawn musuh langsung, gunakan method SpawnEnemies yang sesuai di EnemySpawner.

                Debug.Log($"[LEVEL GEN] Success on attempt {attempts + 1} ({floor.Count} tiles)");
                return;
            }

            attempts++;
            Debug.Log($"[LEVEL GEN] Attempt {attempts} too small ({floor.Count}) – retrying...");
        }

        Debug.LogError("Failed to generate valid map after max attempts!");
    }

    // Random walk generator
    private HashSet<Vector2Int> GenerateFloor()
    {
        Vector2Int pos = startOffset;
        HashSet<Vector2Int> floor = new HashSet<Vector2Int>();

        for (int i = 0; i < walkSteps; i++)
        {
            for (int x = -stampSize; x <= stampSize; x++)
            {
                for (int y = -stampSize; y <= stampSize; y++)
                {
                    Vector2Int p = pos + new Vector2Int(x, y);
                    floor.Add(p);
                    floorTilemap.SetTile((Vector3Int)p, floorTile);
                }
            }

            pos += GetRandomDirection();
        }

        return floor;
    }

    // Wall generator
    private void GenerateWalls(HashSet<Vector2Int> floor)
    {
        HashSet<Vector2Int> walls = new HashSet<Vector2Int>();

        foreach (var pos in floor)
        {
            foreach (var dir in GetDirs())
            {
                Vector2Int np = pos + dir;
                if (!floor.Contains(np))
                    walls.Add(np);
            }
        }

        foreach (var w in walls)
            wallTilemap.SetTile((Vector3Int)w, wallTile);
    }

    // Safe player spawn
    private Vector2Int PickSafeStartTile(HashSet<Vector2Int> floor)
    {
        Vector2Int sum = Vector2Int.zero;

        foreach (var f in floor)
            sum += f;

        Vector2Int avg = sum / floor.Count;

        if (floor.Contains(avg)) return avg;

        foreach (var f in floor) return f;

        return Vector2Int.zero;
    }

    private Vector2Int GetRandomDirection()
    {
        int r = Random.Range(0, 4);
        return r switch
        {
            0 => Vector2Int.up,
            1 => Vector2Int.down,
            2 => Vector2Int.left,
            3 => Vector2Int.right,
            _ => Vector2Int.zero
        };
    }

    private List<Vector2Int> GetDirs()
    {
        return new List<Vector2Int>
        {
            Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right,
            new Vector2Int(1,1), new Vector2Int(1,-1), new Vector2Int(-1,1), new Vector2Int(-1,-1)
        };
    }

    public Tilemap GetFloorTilemap() => floorTilemap;
}
