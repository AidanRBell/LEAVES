using UnityEngine;

public class Laser : MonoBehaviour
{
    public int id;
    public float speed;
    [SerializeField] LayerMask moldLayer, wallLayer;
    [SerializeField] CH1L1 chili;

    Rigidbody2D body;
    Animator anim;

    bool moving = false;
    Vector2 shootDir;

    private void Start()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        if (moving)
            body.linearVelocity = shootDir;
    }

    public void Shoot(Vector2 spawnPos, Vector2 direction, float speed)
    {
        transform.position = spawnPos;
        shootDir = direction * speed;
        moving = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((moldLayer & (1 << collision.gameObject.layer)) != 0)
        {
            if (collision.TryGetComponent<MoldEye>(out MoldEye eye))
            {
                eye.Hit();
                Hit();
            }
            else if (collision.TryGetComponent<MoldCanon>(out MoldCanon canon))
            {
                canon.Hit();
                Hit();
            }
            else if (collision.TryGetComponent<MoldBullet>(out MoldBullet bullet))
                bullet.Hit();
        }
        else if ((wallLayer & (1 << collision.gameObject.layer)) != 0) // if game object isn't in the wall layer mask
            Hit();

        
    }

    void Hit()
    {
        moving = false;
        anim.SetBool("Hit", true);
        body.linearVelocity = Vector2.zero;
    }

    void EndOfHitAnimation()
    {
        anim.SetBool("Hit", false);
        chili.LaserConcluded(id);
    }
}
