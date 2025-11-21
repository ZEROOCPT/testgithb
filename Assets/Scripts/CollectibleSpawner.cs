using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Tilemaps;

public class CollectibleSpawner : MonoBehaviour
{
    [System.Serializable]
    public class CollectibleEntry
    {
        public GameObject prefab;
        public int amountToSpawn;
    }

    public List<CollectibleEntry> collectibles = new List<CollectibleEntry>();

    public void SpawnCollectibles(HashSet<Vector2Int> floorPositions, Vector2Int playerStartPosition, Tilemap floorTilemap)
    {
        List<Vector2Int> spawnPoints = floorPositions.ToList();
        spawnPoints.Remove(playerStartPosition);

        foreach (var collectible in collectibles)
        {
            if (collectible.prefab == null || collectible.amountToSpawn <= 0) continue;

            int spawnCount = Mathf.Min(collectible.amountToSpawn, spawnPoints.Count);

            for (int i = 0; i < spawnCount; i++)
            {
                if (spawnPoints.Count == 0) break;

                int randomIndex = Random.Range(0, spawnPoints.Count);
                Vector2Int spawnTile = spawnPoints[randomIndex];
                spawnPoints.RemoveAt(randomIndex);

                Vector3Int cellPos = new Vector3Int(spawnTile.x, spawnTile.y, 0);
                Vector3 worldPos = floorTilemap.CellToWorld(cellPos) + new Vector3(0.5f, 0.5f, 0);

                GameObject obj = Instantiate(collectible.prefab, worldPos, Quaternion.identity);

                // AUTO TAG
                if (!obj.CompareTag("Collectible"))
                    obj.tag = "Collectible";

                // AUTO COLLIDER
                var col = obj.GetComponent<Collider2D>();
                if (col == null)
                    col = obj.AddComponent<CircleCollider2D>();

                col.isTrigger = true;
            }
        }
    }
}
