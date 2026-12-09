using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

public class VinePaddle : MonoBehaviour
{
    public bool isRightPaddle;
    public HingeJoint2D hinge;

    private void Start()
    {
        hinge = GetComponent<HingeJoint2D>();
    }

    // Returns the angle between two points. Range is of [-180,180]
    private float angleBetweenPoints(Vector2 p1, Vector2 p2)
    {
        float diffX = (p1.x - p2.x),
              diffY = (p1.y - p2.y);
        return Mathf.Atan2(diffX, diffY) * Mathf.Rad2Deg;
    }

}
