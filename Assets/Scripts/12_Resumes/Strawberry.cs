using UnityEngine;
using static Unity.Collections.AllocatorManager;

public class Strawberry : MonoBehaviour
{
    public float walkSpeed;
    public int resumesLeft;

    public LayerMask boundaryLayer, pedestrianLayer;

    [SerializeField] Transform feet;
    float radius = 0.2f; // the radius of the detection box used to check if this strawberry is within the boundaryLayer

    Animator anim;
    Rigidbody2D body;

    private void Start()
    {
        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();
    }

    public void Walk(int x, int y)
    {
        Vector2 newPos;

        if (x != 0 && y != 0) // diagonal
        {
            float pythagoreansTax = Mathf.Sqrt(walkSpeed * walkSpeed);
            newPos = new Vector2(transform.position.x + (x * pythagoreansTax * Time.fixedDeltaTime), transform.position.y + (y * pythagoreansTax * Time.fixedDeltaTime));
        }
        else // cardinal direction
            newPos = new Vector2(transform.position.x + (x * walkSpeed * Time.fixedDeltaTime), transform.position.y + (y * walkSpeed * Time.fixedDeltaTime));

        body.MovePosition(newPos);

        //if (SpatulaProjectedInBounds(newPos))
        //    body.MovePosition(newPos);
        //    //transform.position = newPos;
    }

    // if this doesn't work, it could be because the strawberry is constantly colliding with the boundaries hitbox
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == pedestrianLayer)
        {
            collision.gameObject.GetComponent<Pedestrian>().ReceiveResume();
            resumesLeft--;
        }
    }

    bool IsInBoundaries(Vector2 projectedPoint)
    {
        Collider2D walkingBoundaries = Physics2D.OverlapCircle(projectedPoint, radius, boundaryLayer);

        return walkingBoundaries != null;
    }
}
