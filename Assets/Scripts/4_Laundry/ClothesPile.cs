using Unity.VisualScripting;
using UnityEngine;

public class ClothesPile : MonoBehaviour
{
    bool continueMoving = true;
    Vector2 endPos;
    Vector2 vel;
    public float moveTime = 3;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        endPos = new Vector2(transform.position.x, transform.position.y + 10f);
    }

    // Update is called once per frame
    void Update()
    {
        // maybe have it wait a second before smooth damping, or find a way to tie the animation in with the tosser

        if (continueMoving)
        {
            if (closeEnough(transform.position, endPos, 0.05f))
                continueMoving = false;
            else
                transform.position = Vector2.SmoothDamp(transform.position, endPos, ref vel, moveTime * Time.deltaTime);
        }

    }

    bool closeEnough(Vector2 v1, Vector2 v2, float maxDiff)
    {
        if (Mathf.Abs(v1.x - v2.x) > maxDiff)
            return false;
        if (Mathf.Abs(v1.y - v2.y) > maxDiff)
            return false;

        return true;
    }
}
