using JetBrains.Annotations;
using UnityEngine;

public class Iron : MonoBehaviour
{
    [SerializeField] float turnSpeed, driveSpeed;
    [SerializeField] LayerMask wrinkleEntryLayer, clothingLayer;

    Rigidbody2D body;
    Animator anim;

    PlayerControls controls;
    bool left, right, up, down, action;
    Vector2 analogInput = Vector2.zero;

    Vector2 grindDir;

    Wrinkle currWrinkle;
    string entryPointName = "";

    enum IronState
    {
        idle, // state for if player is idle, turning, driving, or a combination of them
        hitstun,
        grinding,
        won,
        lost,
    } [SerializeField] IronState state;

    private void Start()
    {
        state = IronState.idle;

        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();

        currWrinkle = null;
    }

    private void FixedUpdate()
    {
        setAnalogInput();
        anim.SetInteger("TurnDir", (int) -analogInput.x);

        if (state == IronState.idle)
        {
            Turn(-analogInput.x);
            if (up || action)
                Drive();
        }
        else if (state == IronState.grinding)
        {
            body.linearVelocity = grindDir.normalized * driveSpeed;
        }
    }


    void Turn(float dir)
    {
        if (dir == 0) return;

        float rotation = body.rotation;
        body.SetRotation(rotation + dir * turnSpeed);
    }

    void Drive()
    {
        body.AddForce(transform.up * driveSpeed);
    }

    void StartGrinding(float angleToFace)
    {
        state = IronState.grinding;
        body.linearVelocity = Vector2.zero;

        body.rotation = Mathf.Repeat(angleToFace + 90f, 360f); ;
    }

    void StopGrinding()
    {
        state = IronState.idle;
        grindDir = Vector2.zero;

        if (currWrinkle != null)
            currWrinkle.IronFinishedIroning();

        currWrinkle = null;
        entryPointName = "";
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (state == IronState.grinding && (clothingLayer & (1 << collision.gameObject.layer)) != 0)
        {
            if (currWrinkle != null) currWrinkle.IronFinishedIroning();
            state = IronState.idle;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((wrinkleEntryLayer & (1 << collision.gameObject.layer)) != 0)
        {
            if (state == IronState.idle)
            {
                currWrinkle = collision.gameObject.GetComponentInParent<Wrinkle>();

                if (currWrinkle != null && currWrinkle.isIronAlignedProperly(transform, collision.gameObject.name))
                {
                    entryPointName = collision.gameObject.name;
                    grindDir = currWrinkle.getDirToMove(entryPointName);
                    float a = currWrinkle.getAngleToFace(entryPointName);
                    StartGrinding(a);
                }
            }
            else if (state == IronState.grinding)
            {
                if (!collision.gameObject.name.Equals(entryPointName))
                    StopGrinding();
            }
        }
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

        controls.Player.Up.performed += ctx => up = true;
        controls.Player.Up.canceled += ctx => up = false;

        controls.Player.Down.performed += ctx => down = true;
        controls.Player.Down.canceled += ctx => down = false;

        controls.Player.Action.performed += ctx => action = true;
        controls.Player.Action.canceled += ctx => action = false;
    }

    private void disableControls()
    {
        controls.Player.Left.performed -= ctx => left = true;
        controls.Player.Left.canceled -= ctx => left = false;

        controls.Player.Right.performed -= ctx => right = true;
        controls.Player.Right.canceled -= ctx => right = false;

        controls.Player.Up.performed -= ctx => up = true;
        controls.Player.Up.canceled -= ctx => up = false;

        controls.Player.Down.performed -= ctx => down = true;
        controls.Player.Down.canceled -= ctx => down = false;

        controls.Player.Action.performed -= ctx => action = true;
        controls.Player.Action.canceled -= ctx => action = false;

        controls.Disable();
    }

    void setAnalogInput()
    {
        float x = 0, y = 0;

        if (right) x++;
        if (left) x--;

        if (up) y++;
        if (down) y--;

        analogInput = new Vector2(x, y);
    }
}
