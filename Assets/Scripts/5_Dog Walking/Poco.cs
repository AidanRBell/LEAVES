using UnityEngine;

public class Poco : MonoBehaviour
{
    bool flying = false;
    Animator anim;
    Rigidbody2D body;

    [SerializeField] float rotateSpeed;
    float flyingYVel;
    
    Vector3 velRef;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (flying)
        {
            transform.Rotate(new Vector3(0, 0, rotateSpeed * Time.deltaTime));
        }
    }

    public void getHit(float _yVel, float relHeightDiff)
    {
        flying = true;
        anim.SetTrigger("Hit");

        body.constraints &= RigidbodyConstraints2D.FreezePositionX;
        body.constraints &= RigidbodyConstraints2D.FreezePositionY;
    }
}
