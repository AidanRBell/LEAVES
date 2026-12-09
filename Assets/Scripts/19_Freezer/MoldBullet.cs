using UnityEngine;

public class MoldBullet : MonoBehaviour
{
    public int id;
    public float rotationSpeed;
    bool moving;
    [SerializeField] LayerMask ch1l1Layer, wallLayer;
    [SerializeField] MoldManager manager;

    Vector2 moveDir;

    Rigidbody2D body;
    Animator anim;

    private void Start()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        if (moving)
        {
            body.linearVelocity = moveDir;
            body.rotation += rotationSpeed;
        }
    }

    public void Hit()
    {
        moving = false;
        body.linearVelocity = Vector2.zero;
        //parentAnim.SetBool("Hit", true);

        EndOfHitAnimation(); // REMOVE ONCE HIT ANIMATION IS IMPLEMENTED
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((ch1l1Layer & (1 << collision.gameObject.layer)) != 0)
            collision.gameObject.GetComponent<CH1L1>().GetHit();
        else if ((wallLayer & (1 << collision.gameObject.layer)) == 0) // if game object isn't in the wall layer mask
            return;

        Hit();
    }

    public void FIRE(Vector2 pos, Vector2 dir, float speed)
    {
        transform.position = pos;
        moveDir = dir * speed;
        moving = true;
    }

    void EndOfHitAnimation()
    {
        manager.MoldBulletConcluded(id);
    }
}
