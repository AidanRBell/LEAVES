using UnityEngine;
using System.Collections.Generic;

public class Bed : MonoBehaviour
{
    [SerializeField] Transform[] corners;
    PolygonCollider2D polyCol;

    public Vector2[] GetCornerCoordinates()
    {
        Vector2[] points = new Vector2[4];

        for (int i = 0; i < corners.Length; i++)
            points[i] = corners[i].position;

        return points;
    }

    public float getHighestCollisionPointY()
    {
        polyCol = GetComponent<PolygonCollider2D>();
        Vector2[] colliderPoints = polyCol.GetPath(0);

        float highest = colliderPoints[0].y;
        for (int i = 1; i < colliderPoints.Length; i++)
        {
            if (colliderPoints[i].y > highest)
                highest = colliderPoints[i].y;
        }

        Debug.Log("highest = " + highest);

        return highest;
    }
}
