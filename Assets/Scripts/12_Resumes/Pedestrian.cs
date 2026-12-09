using UnityEngine;

public class Pedestrian : MonoBehaviour
{
    public float walkSpeed;

    public bool isReading;

    Animator anim;
    Rigidbody2D body;

    void Start()
    {
        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (!isReading)
            Walk();
    }

    public void ReceiveResume()
    {
        isReading = true;
        GetComponent<BoxCollider2D>().enabled = false;
    }

    void Walk()
    {

    }

}
