using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class OnionGuy : MonoBehaviour
{

    Rigidbody2D body;
    Animator anim;

    PlayerControls controls;
    bool left, right, up, down, action, pause;
    Vector2 analogInput = Vector2.zero;

    public float waddleVelocity, driftVelocity;
    Vector2 waddleVec;

    public Transform groundCheck;
    public Vector2 groundCheckSize = new Vector2(0.5f, 0.1f);
    public LayerMask stageLayer;

    [SerializeField] private bool onGround;

    public float jumpForce; // force for a jump at just one frame
    public float airStallForce, maxAirStallTime;
    private float airStallTimer;

    bool won = false,
         lost = false;

    enum OnionState
    {
        idle,
        waddling,
        jumpsquat,
        midair,
        won,
        lost
    }
    [SerializeField] OnionState state;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        state = OnionState.idle;

        waddleVec = new Vector2(waddleVelocity, 0);

        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();
    }


    private void FixedUpdate()
    {
        setAnalogInput();

        onGround = isGrounded();

        if (state == OnionState.idle)
        {
            if (!onGround)
                GoIntoMidAir();
            else
            {
                if (analogInput.x != 0)
                    GoIntoWaddle();
                else
                    decreaseGroundedVelocity();
            }
        }
        else if (state == OnionState.waddling)
        {
            if (!onGround)
                GoIntoMidAir();
            else
            {
                if (analogInput.x == 0)
                    GoIntoIdle();
                else
                    Waddle();
            }
        }
        else if (state == OnionState.midair)
        {
            if (onGround)
            {
                if (analogInput.x == 0)
                    GoIntoIdle();
                else
                    Waddle();
            }
            else
            {
                if (analogInput.x != 0)
                    AirDrift();

                if (action)
                    AirStall();
                else // prevents players gaining additional jump height after already having let go
                    airStallTimer = 0;
            }
        }
    }

    void GoIntoIdle()
    {
        state = OnionState.idle;

        anim.SetBool("Waddle", false);
        anim.SetBool("Grounded", true);
    }

    void GoIntoWaddle()
    {
        state = OnionState.waddling;

        anim.SetBool("Waddle", true);
        anim.SetBool("Grounded", true);

        Waddle();
    }

    void GoIntoMidAir()
    {
        state = OnionState.midair;

        anim.SetBool("Grounded", false);
        anim.SetBool("Waddle", false);
    }

    private void JumpSquat(InputAction.CallbackContext context)
    {
        if (state != OnionState.idle) return;
        state = OnionState.jumpsquat;

        airStallTimer = maxAirStallTime;

        anim.SetTrigger("JumpSquat");
    }

    // Called at the end of the jumpsquat animation
    public void Jump()
    {
        GoIntoMidAir();

        body.linearVelocity = new Vector2(body.linearVelocityX, jumpForce * Time.fixedDeltaTime);
        // does the actual jump
    }

    // simply continues with the same velocity as jumping was
    void AirStall()
    {
        if (airStallTimer > 0)
        {
            body.linearVelocity = new Vector2(body.linearVelocityX, jumpForce * Time.fixedDeltaTime);

            airStallTimer -= Time.fixedDeltaTime;
        }
    }

    void AirDrift()
    {

    }


    void Waddle()
    {
        body.linearVelocity = waddleVec * analogInput.x * Time.fixedDeltaTime; // since onion guy is grounded, linVel.y = 0, so making it negative doesn't matter
    }

    void decreaseGroundedVelocity()
    {
        float x = body.linearVelocityX;

        if (Mathf.Abs(x) <= 0.1f) // if linear velocity is essentially 0, just make it 0
            body.linearVelocityX = 0;
        else
            body.linearVelocity *= 0.85f; // decreases linear velocity
    }

    bool isGrounded()
    {
        return Physics2D.OverlapBox(
            groundCheck.position,
            groundCheckSize,
            0f,
            stageLayer
        );
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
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

        controls.Player.Action.performed += JumpSquat;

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

        controls.Player.Action.performed -= JumpSquat;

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
