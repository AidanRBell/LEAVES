//using System.Collections.Generic;
//using UnityEngine.Tilemaps;
//using UnityEngine;

//public class DrivewayToJSON
//{
//    List<DrivewayObstacle> obstacles;

//    //public TileBase getTile(int tileIndex)
//    //{
//    //    return tiles[tileIndex];
//    //}

//    //public Vector3Int getObjectSize(int tileIndex)
//    //{
//    //    return sizes[tileIndex];
//    //}

//    //public Vector3Int getObjectSize(TileBase tile)
//    //{
//    //    int i = 0;
//    //    foreach (TileBase t in tiles)
//    //    {
//    //        if (t.Equals(tile))
//    //            return sizes[i];
//    //        i++;
//    //    }

//    //    return new Vector3Int(-1, -1, -1);
//    //}

//    public void InitializeObstaclesList(Tilemap tilemap, TileBase[] tiles, Vector2Int[] sizes, bool print)
//    {
//        int tileIndex;
//        TileBase t;
//        Vector3Int currCell;
//        for (int i = 0; i < 8; i++)
//        {
//            for (int j = 0; j < 8; j++)
//            {
//                currCell = new Vector3Int(i, j, 0);
//                t = tilemap.GetTile(currCell);
//                tileIndex = findObstacleTileIndex(t);

//                if (tileIndex > 0)
//                    obstacles.Add(new DrivewayObstacle(tileIndex, currCell));
//                if (print)
//                    Debug.Log($"{tiles[tileIndex].ToString()} at {currCell.ToString()} with size {sizes[tileIndex].ToString()}");
//            }
//        }
//    }

//    int findObstacleTileIndex(TileBase t)
//    {
//        if (t != null)
//            for (int i = 0; i < tiles.Count; i++)
//                if (tiles[i].Equals(t)) return i;

//        return -1;
//    }

//    string ObstacleListToJSON()
//    {
//        return "";
//    }

//    void SaveToJSON(string filename, string jsonText)
//    {

//    }
//}

//public class DrivewayObstacle
//{
//    public int obstacleIndex;
//    public Vector3Int position;

//    public DrivewayObstacle(int obsIndex, Vector3Int pos)
//    {
//        obstacleIndex = obsIndex;
//        position = pos;
//    }
//}
