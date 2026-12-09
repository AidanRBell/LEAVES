using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public class Nut : MonoBehaviour
{
    [SerializeField] [TagSelector] string stage;

    Rigidbody2D body;
    Animator anim;

    public bool hitGround = false, walking = false;
    public float walkSpeed, initialBoost;
    Vector2 walkVec;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnEnable()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        walkVec = new Vector2(-walkSpeed, 0);
        
        body.linearVelocity = new Vector2(-initialBoost, 0.1f); // give an initial boost back
    }

    private void FixedUpdate()
    {
        if (walking)
            body.linearVelocity = walkVec;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == stage)
        {
            hitGround = true;
            anim.SetTrigger("HitGround");
        }
    }

    void beginWalking()
    {
        hitGround = false;
        walking = true;
    }
}
