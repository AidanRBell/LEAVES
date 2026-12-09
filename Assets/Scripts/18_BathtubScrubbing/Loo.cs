using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Loo : MonoBehaviour
{
    [SerializeField] float force;


    Rigidbody2D body;
    Animator anim;

    PlayerControls controls;
    bool left, right;
    int xInput = 0;

    Vector2 leftForce, rightForce;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();

        leftForce = new Vector2(-force, 0);
        rightForce = new Vector2(force, 0);
    }

    private void FixedUpdate()
    {
        setXInput();

        if (xInput == 1)
            body.AddForce(rightForce);
        else if (xInput == -1)
            body.AddForce(leftForce);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(collision.gameObject.name);
    }

    private void OnEnable()
    {
        enableControls();
    }

    private void OnDisable()
    {
        disableControls();
    }

    private void enableControls()
    {
        controls = new PlayerControls();
        controls.Enable();

        controls.Player.Left.performed += ctx => left = true;
        controls.Player.Left.canceled += ctx => left = false;

        controls.Player.Right.performed += ctx => right = true;
        controls.Player.Right.canceled += ctx => right = false;
    }

    private void disableControls()
    {
        controls.Player.Left.performed -= ctx => left = true;
        controls.Player.Left.canceled -= ctx => left = false;

        controls.Player.Right.performed -= ctx => right = true;
        controls.Player.Right.canceled -= ctx => right = false;

        controls.Disable();
    }

    void setXInput()
    {
        xInput = 0;

        if (right) xInput++;
        if (left) xInput--;
    }

}
