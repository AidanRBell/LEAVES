using Unity.VisualScripting;
using UnityEngine;

public class Wrinkle : MonoBehaviour
{
    public int id;

    [SerializeField] Transform start, end;
    [SerializeField] BoxCollider2D hitbox;
    [SerializeField] float maxAngleDif;

    public float startEndAngle, endStartAngle;
    public Vector2 startEndVec, endStartVec;

    [SerializeField] WrinklyClothes manager;

    void Start()
    {
        startEndVec = getDirVec(start.position, end.position);
        startEndAngle = getAngleFromVec(startEndVec);

        endStartVec = getDirVec(end.position, start.position);
        endStartAngle = getAngleFromVec(endStartVec);
    }

    public bool isIronAlignedProperly(Transform iron, string entryPointName)
    {
        float ironAdjustedAngle = Mathf.Repeat(iron.eulerAngles.z + 90f, 360f);

        float wrinkleAngle;
        if (entryPointName.Equals(start.gameObject.name))
            wrinkleAngle = startEndAngle;
        else
            wrinkleAngle = endStartAngle;

        if (areAnglesCloseEnough(wrinkleAngle, ironAdjustedAngle, maxAngleDif))
        {
            IronIsIroning();
            return true;
        }

        return false;
    }

    void IronIsIroning()
    {
        hitbox.enabled = false;
    }

    public void IronFinishedIroning()
    {
        manager.DeactivateWrinkle(id);
    }

    public Vector2 getExitPoint(string entryPointName)
    {
        hitbox.enabled = false;

        if (entryPointName.Equals(start.gameObject.name))
            return end.position;
        else
            return start.position;
    }

    // tinkering
    public float getAngleToFace(string entryPointName)
    {
        if (entryPointName.Equals(start.gameObject.name))
            return endStartAngle;
        else
            return startEndAngle;
    }

    public Vector2 getDirToMove(string entryPointName)
    {
        if (entryPointName.Equals(start.gameObject.name))
            return startEndVec;
        else
            return endStartVec;
    }

    Vector2 getDirVec(Vector2 entry, Vector2 exit)
    {
        return exit - entry;
    }

    float getAngleFromVec(Vector2 dir)
    {
        return Mathf.Repeat(Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg, 360f);
    }


    bool areAnglesCloseEnough(float a1, float a2, float maxDif)
    {
        return Mathf.Abs(a1 - a2) <= maxDif;
    }
    //Vector2 exitPoint;
    //if (entryPoint.Equals(start.gameObject))
    //    exitPoint = end.position;
    //else
    //    exitPoint = start.position;

    //Vector2 dir = exitPoint - (Vector2) entryPoint.transform.position;
    //float wrinkleAngle = Mathf.Repeat(Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg, 360f);

    //float ironAdjustedAngle = Mathf.Repeat(iron.eulerAngles.z + 90f, 360f);

    //Debug.Log($"Wrinkle angle = {wrinkleAngle}, Iron angle (adjusted) = {ironAdjustedAngle}");

    //return areAnglesCloseEnough(wrinkleAngle, ironAdjustedAngle, maxAngleDif);

}
