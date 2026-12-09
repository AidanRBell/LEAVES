using Unity.VisualScripting;
using UnityEngine;

public class Ivy : MonoBehaviour
{
    public bool TESTING = false;


    public bool inControl = false;
    public int id;
    public float walkSpeed;
    public float bedHighestPointY;
    public Transform feetPoint;

    int startingRenderOrder;
    int behindBedRenderOrder = -3;

    Rigidbody2D body;
    Animator anim;
    SpriteRenderer spriteRenderer; // only used in dev

    public void StartUp()
    {
        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        startingRenderOrder = spriteRenderer.sortingOrder;
    }

    private void FixedUpdate()
    {
        if (inControl)
        {
            if (spriteRenderer.sortingOrder == startingRenderOrder && feetPoint.position.y > bedHighestPointY)
                spriteRenderer.sortingOrder = behindBedRenderOrder;
            else if (spriteRenderer.sortingOrder == behindBedRenderOrder && feetPoint.position.y < bedHighestPointY)
                spriteRenderer.sortingOrder = startingRenderOrder;
        }
    }

    public void Walk(Vector2 dir)
    {
        body.linearVelocity = walkSpeed * Time.deltaTime * dir.normalized;
        anim.SetInteger("X", (int) dir.x);
        anim.SetInteger("Y", (int) dir.y);
    }

    public void StartInterval()
    {
        inControl = true;
        anim.SetBool("Controlled", inControl);
    }

    public void EndInterval()
    {
        body.linearVelocity = Vector2.zero;
        inControl = false;
        anim.SetBool("Controlled", inControl);
        anim.SetInteger("X", 0);
        anim.SetInteger("X", 0);
    }

}
