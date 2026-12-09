using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEditor.Search;
using UnityEngine;

public class Mouse : MonoBehaviour
{
    public int id = -1;
    public bool isLeader = false;
    public float moveDurr;
    float timer = 0;
    public float delay;
    public Queue<Vector2> pathQueue = new Queue<Vector2>();
    public Vector2 prev, next;

    public int layerOrder = 0;

    bool keepMoving = true;

    [SerializeField] MouseManager manager;

    private void FixedUpdate()
    {
        if (keepMoving)
        {
            if (delay > 0)
                delay -= Time.fixedDeltaTime;
            else
            {
                if (timer < moveDurr)
                {
                    timer += Time.fixedDeltaTime;
                    float t = timer / moveDurr;
                    transform.position = Vector2.Lerp(prev, next, t);

                    if (closeEnough(transform.position, next, 0))
                    {
                        HitCrossRoad();
                    }
                }
                else
                    timer = 0f;
            }
        }

    }

    public void HitCrossRoad()
    {
        if (isLeader)
            manager.NewPath();

        prev = next;
        next = pathQueue.Dequeue();

        transform.position = prev;
    }

    bool closeEnough(Vector2 v1, Vector2 v2, float maxDiff)
    {
        if (Mathf.Abs(v1.x - v2.x) > maxDiff)
            return false;
        if (Mathf.Abs(v1.y - v2.y) > maxDiff)
            return false;

        return true;
    }

    public void Freeze()
    {
        keepMoving = false;
    }

    public void ToggleSilhouette(bool show)
    {
        if (!isLeader) return;

        Animator anim = GetComponent<Animator>();

        if (show)
            anim.SetInteger("Dir", dirMoving());
        else
            anim.SetInteger("Dir", 0);
    }

    // 1 = left, 2 = right, 3 = up, 4 = down
    private int dirMoving()
    {
        if (prev.y == next.y)
        {
            if (next.x > prev.x) return 1;
            else return 2;
        }
        else
        {
            if (next.y > prev.y) return 3;
            else return 4;
        }
    }





}