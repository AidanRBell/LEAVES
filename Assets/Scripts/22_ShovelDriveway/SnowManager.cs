using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using UnityEngine.AI;
using UnityEditor.ShaderKeywordFilter;

// Reminder note: the invisible tile is 2 left of the snow tile

public class SnowManager : MonoBehaviour
{
    Tilemap tilemap; // valid tile are from bottom left: [0,0] to top right: [7,7]
    List<Vector3Int> activeSnowTiles;

    [SerializeField] TileBase snowTile;

    [SerializeField] LayerMask gulpLayer;

    private void Start()
    {
        tilemap = GetComponent<Tilemap>();
    }

    // Initializes the activeSnowTiles list from: the spaces that obstacles DONT already inhabit
    public void initializeSnowTilesFromObstacles(Tilemap t)
    {
        if (tilemap == null) tilemap = GetComponent<Tilemap>();

        activeSnowTiles = new List<Vector3Int>();

        Vector3Int tile;
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                tile = new Vector3Int(i, j, 0);
                if (!t.HasTile(tile))
                {
                    tilemap.SetTile(tile, snowTile);
                    activeSnowTiles.Add(tile);
                }
            }
        }
    }

    public void RemoveSnowTile(Vector3Int tile)
    {
        if (activeSnowTiles.Count == 0) return;
        else if (tilemap.HasTile(tile))
        {
            tilemap.SetTile(tile, null);
            activeSnowTiles.Remove(tile); // maybe have the tile slowly fade out across 5 seconds if thats possible
        }

        if (activeSnowTiles.Count <= 0)
        {
            Debug.Log("Win Condition!!");
        }
    }

}

    //// Initializes the activeSnowTiles list from: the already placed snow tiles
    //void initializeSnowTilesFromSnow()
    //{
    //    activeSnowTiles = new List<Vector3Int>();

    //    Vector3Int checking;
    //    for (int i = 0; i < 8; i++)
    //    {
    //        for (int j = 0; j < 8; j++)
    //        {
    //            checking = new Vector3Int(i, j, 0);
    //            if (tilemap.HasTile(checking))
    //                activeSnowTiles.Add(checking);
    //        }
    //    }
    //}