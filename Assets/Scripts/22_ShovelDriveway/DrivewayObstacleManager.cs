using NUnit.Framework;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using UnityEditor.U2D.Aseprite;
using JetBrains.Annotations;
using UnityEngine.AI;
using Unity.VisualScripting;

public class DrivewayObstacleManager : MonoBehaviour
{
    Tilemap tilemap;

    [SerializeField] TileBase[] tiles;
    [SerializeField] Vector2Int[] sizes;
    
    [SerializeField] SnowManager snowManager;

    [SerializeField] Gulp gulp;
    [SerializeField] Vector3Int gulpSpawn;

    [SerializeField] int currTilemapDifficulty;
    static string jsonFileTemplate = "drivewayTilemapsX.json"; // X = difficulty level: [1,5]

    /**
     * Tilemap JSON structures:
     *      - There are 5 json files, each holding tilemap loadouts matching the corresponding difficulty level:
     *          1. drivewayTilemaps1.json
     *          2. drivewayTilemaps2.json
     *          3. drivewayTilemaps3.json
     *          4. drivewayTilemaps4.json
     *          5. drivewayTilemaps5.json
     *      - Each json file will contain multiple Tilemap Loadouts
     *      - Each Tilemap loadout consists of a List of DrivewayObstacle's
     */

    private void Start()
    {
        tilemap = GetComponent<Tilemap>();

        LoadTilemap(1);
    }

    void LoadObstacle(int tileIndex, Vector2Int spawnTile)
    {
        Vector2Int size = sizes[tileIndex];

        // Exception clauses
        if (tileIndex < 0 || tileIndex >= tiles.Length)
        {
            Debug.LogError("invalid tileIndex: " + tileIndex);
            return;
        }
        if (spawnTile.x + size.x - 1> 7 || spawnTile.y + size.y - 1 > 7 || spawnTile.x < 0 || spawnTile.y < 0)
        {
            Debug.LogError($"invalid spawn tile ({spawnTile.ToString()}) or tile size ({size.ToString()})");
            return;
        }

        tilemap.SetTile((Vector3Int) spawnTile, tiles[tileIndex]);

        // makes every tile of the specified size, except the spawn tile, be set to the invisible tile
        Vector3Int pos;
        for (int i = 0; i < size.x; i++)
        {
            for (int j = 0; j < size.y; j++)
            {
                if (i != 0 || j != 0)
                {
                    pos = (Vector3Int)(spawnTile + new Vector2Int(i, j));
                    if (tilemap.HasTile(pos))
                        Debug.LogError($"currCell {pos} is trying to be filled in more than once.");
                    else 
                        tilemap.SetTile((Vector3Int) (spawnTile + new Vector2Int(i,j)), tiles[0]);
                }
            }
        }
    }

    ObstacleTilemapConfig GetCurrentTilemapConfig(int difficulty, bool print)
    {
        ObstacleTilemapConfig obstacleList = new ObstacleTilemapConfig();

        for (int i = 0; i < 8; i++)
            for (int j = 0; j < 8; j++)
            {
                Vector3Int cell = new Vector3Int(i, j, 0);
                TileBase t = tilemap.GetTile(cell);
                int x = GetTileIndex(t);
                if (x > 0)
                    obstacleList.obstacles.Add(new DrivewayObstacle(x, cell, sizes[x], tiles[x].name));
            }

        if (print)
        {
            foreach (DrivewayObstacle o in obstacleList.obstacles)
                Debug.Log(o.ToString());
        }

        return obstacleList;
    }

    void SaveTilemap()
    {

    }


    /**
     * Json Testing: heres how you would convert a single DrivewayObstacle to JSON, and JSON text to a DrivewayObstacle
     */
    //DrivewayObstacle ob = new DrivewayObstacle(1, Vector3Int.zero, new Vector2Int(2,1), "Bike - Horizontal");
    //string json = JsonUtility.ToJson(ob);
    //DrivewayObstacle frankenOb = JsonUtility.FromJson<DrivewayObstacle>(json);
    void LoadTilemap(int difficulty)
    {
        ObstacleTilemapConfig obstacleList = GetCurrentTilemapConfig(-1, true); // dont keep, just for testing
        ClearTilemap();

        List<string> stringList = new List<string>();
        stringList.Add("hello");
        stringList.Add("new");
        stringList.Add("world");

        string json = JsonUtility.ToJson(obstacleList, true);
        Debug.Log(json);

        foreach (DrivewayObstacle o in obstacleList.obstacles)
            LoadObstacle(o.obstacleIndex, (Vector2Int)o.position);

        CreateInvisibleBorder();
    }


    void ClearTilemap()
    {
        Vector3Int cell;
        for (int i = 0; i < 8; i++)
            for (int j = 0; j < 8; j++)
            {
                cell = new Vector3Int(i, j, 0);
                tilemap.SetTile(cell, null);
            }
    }

    // creates a border of invisible tiles around the grid [0,0] to [7,7]
    void CreateInvisibleBorder()
    {
        Vector3Int c1, c2, c3, c4;
        for (int i = -1; i <= 8; i++)
        {
            c1 = new Vector3Int(i, -1, 0);
            c2 = new Vector3Int(i, 8, 0);
            c3 = new Vector3Int(-1, i, 0);
            c4 = new Vector3Int(8, i, 0);

            tilemap.SetTile(c1, tiles[0]);
            tilemap.SetTile(c2, tiles[0]);
            tilemap.SetTile(c3, tiles[0]);
            tilemap.SetTile(c4, tiles[0]);
        }
    }

    int GetTileIndex(TileBase t)
    {
        if (t == null) return -1;

        int i = 0;
        foreach (TileBase tile in tiles)
        {
            if (tile.Equals(t))
                return i;
            i++;
        }
        return -1;
    }

}

public class ObstacleTilemapConfig
{
    public List<DrivewayObstacle> obstacles;
    public int difficulty = 1;

    public ObstacleTilemapConfig()
    {
        obstacles = new List<DrivewayObstacle>();
    }
    public ObstacleTilemapConfig(int difficulty)
    {
        this.difficulty = difficulty;
        obstacles = new List<DrivewayObstacle>();
    }

    public void SetDifficulty(int d)
        { difficulty = d; }
}

public class DrivewayObstacle
{
    public string name;
    public int obstacleIndex;
    public Vector3Int position;
    public Vector2Int size;

    public DrivewayObstacle(int obsIndex, Vector3Int pos, Vector2Int size, string obsName)
    {
        obstacleIndex = obsIndex;
        position = pos;
        this.size = size;
        name = obsName;
    }

    public override string ToString()
    {
        return $"{name} (index={obstacleIndex}) at cell {position.ToString()} with size {size.ToString()}";
    }
}

