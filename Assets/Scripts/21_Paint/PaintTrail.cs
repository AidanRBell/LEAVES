using Unity.VisualScripting;
using UnityEngine;

public class PaintTrail : MonoBehaviour
{
    [SerializeField] Transform brushTip;

    LineRenderer lineRend;
    Vector2 lastPos;

    public float minTrailDist, simplifyDist;
    int frameCounter = 1;

    PolygonCollider2D unpaintedArea;


    private void Start()
    {
        lineRend = GetComponent<LineRenderer>();

        lineRend.positionCount = 0;
        AddPoint((Vector2) brushTip.position + new Vector2(0,0.1f));
        AddPoint(brushTip.position);
    }

    private void FixedUpdate()
    {
        frameCounter++;
        if (frameCounter % 3 == 0)
        {
            if (Vector2.Distance(lastPos, brushTip.position) >= minTrailDist)
                AddPoint(brushTip.position);
        }
        if (frameCounter % 60 == 0)
        {
            
        }

    }

    bool IsCoveringUnpaintedArea()
    {

        return false;
    }

    void AddPoint(Vector2 pos)
    {
        lineRend.positionCount++;
        int x = lineRend.positionCount;
        lineRend.SetPosition(x - 1, pos);

        lastPos = pos;

        //if (x % 8 == 0)
        //{
        //    lineRend.Simplify(minTrailDist * 3);
        //    Debug.Log($"simplifying");
        //}
    }

    void Simplify()
    {
        lineRend.Simplify(simplifyDist);
    }

    bool EntireWallIsPainted()
    {
        return false;
    }
}
