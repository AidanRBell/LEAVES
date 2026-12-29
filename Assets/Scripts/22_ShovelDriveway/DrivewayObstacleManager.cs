using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System;
using System.IO;

public class DrivewayObstacleManager : MonoBehaviour
{
    [SerializeField] bool TESTING = false;

    Tilemap tilemap;

    [SerializeField] TileBase[] tiles;
    [SerializeField] Vector2Int[] sizes;
    
    [SerializeField] SnowManager snowManager;

    [SerializeField] Gulp gulp;

    [SerializeField] int currDifficulty = 1;

    public enum DevState
    {
        saving,
        loading,
        neither
    } public DevState devState;

    private void Start()
    {
        tilemap = GetComponent<Tilemap>();

        if (!TESTING) currDifficulty = PlayerPrefs.GetInt("Difficulty");
        else
        {
            if (devState == DevState.saving)
                SaveTilemapConfig();
            else if (devState == DevState.loading)
                LoadTilemapConfig();
        }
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
        ObstacleTilemapConfig config = new ObstacleTilemapConfig();

        for (int i = 0; i < 8; i++)
            for (int j = 0; j < 8; j++)
            {
                Vector3Int cell = new Vector3Int(i, j, 0);
                TileBase t = tilemap.GetTile(cell);
                int x = GetTileIndex(t);
                if (x > 1)
                    config.obstacles.Add(new DrivewayObstacle(x, cell, sizes[x], tiles[x].name));
                else if (x == 1)
                    config.gulpSpawnPoint = cell;
            }

        if (print)
        {
            foreach (DrivewayObstacle o in config.obstacles)
                Debug.Log(o.ToString());
        }

        return config;
    }

    void SaveTilemapConfig()
    {
        if (currDifficulty < 1 || currDifficulty > 5)
        {
            Debug.LogError("current Tilemap Difficulty is invalid: " + currDifficulty);
            return;
        }    

        string filePath = Application.dataPath + "/SaveData/drivewayObstacles" + currDifficulty.ToString() + ".sav";
        string json = "";
        if (!File.Exists(filePath))
            File.Create(filePath);
        else
            json = File.ReadAllText(filePath);

        TilemapConfigCollection collection = JsonUtility.FromJson<TilemapConfigCollection>(json);

        if (collection == null || collection.configs == null || collection.configs.Count == 0)
            collection = new TilemapConfigCollection();

        ObstacleTilemapConfig newConfig = GetCurrentTilemapConfig(currDifficulty, false);
        collection.configs.Add(newConfig);

        json = JsonUtility.ToJson(collection);

        File.WriteAllText(filePath, json);

        Debug.Log("SAVES: driveway tilemap");
    }

    void LoadTilemapConfig()
    {
        ClearTilemap();
        CreateInvisibleBorder();

        if (currDifficulty < 1 || currDifficulty > 5)
        {
            Debug.LogError("current Tilemap Difficulty is invalid: " + currDifficulty);
            return;
        }

        string filePath = Application.dataPath + "/SaveData/drivewayObstacles" + currDifficulty.ToString() + ".sav";
        string json = File.ReadAllText(filePath);

        TilemapConfigCollection collection = JsonUtility.FromJson<TilemapConfigCollection>(json);

        if (collection == null || collection.configs == null || collection.configs.Count == 0)
        {
            Debug.LogError($"Unsuccessfully tried to load TilemapConfigCollection from {filePath}");
            return;
        }

        int r = UnityEngine.Random.Range(0, collection.configs.Count);

        ObstacleTilemapConfig config = collection.configs[r];

        foreach (DrivewayObstacle o in config.obstacles)
            LoadObstacle(o.obstacleIndex, (Vector2Int)o.position);

        snowManager.initializeSnowTilesFromObstacles(tilemap);

        gulp.Spawn(config.gulpSpawnPoint);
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

[Serializable]
public class TilemapConfigCollection
{
    public List<ObstacleTilemapConfig> configs;

    public TilemapConfigCollection()
    {
        configs = new List<ObstacleTilemapConfig>();
    }
}


[Serializable]
public class ObstacleTilemapConfig
{
    public List<DrivewayObstacle> obstacles;
    public int difficulty = 1;
    public Vector3Int gulpSpawnPoint;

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

[Serializable]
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
        return $"{name} (indexInMGOrder={obstacleIndex}) at cell {position.ToString()} with size {size.ToString()}";
    }
}

