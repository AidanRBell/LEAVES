using JetBrains.Annotations;
using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class Onion : MonoBehaviour
{
    [SerializeField] float waddleSpeed;
    [SerializeField] float timeToReachMaxSpeed;
    Vector2 waddleVec, vel;

    Rigidbody2D body;
    Animator anim;

    PlayerControls controls;
    bool left, right, up, down, action;
    Vector2 analogInput = Vector2.zero;

    bool bufferedJump = false;
    [SerializeField] float jumpBufferWindow;
    float jumpBufferTimer = 0f;

    [SerializeField] float initialJumpForce, airStallForce, airStallMaxTime;
    [SerializeField] float airStallTimer;

    [SerializeField] float airDriftMaxSpeed, airAccelRate;

    [SerializeField] bool onGround = false;
    [SerializeField] Vector2 groundCheckBoxSize;
    [SerializeField] float groundCheckOffset;
    [SerializeField] LayerMask groundLayer;

    enum OnionState
    {
        idle,
        waddle,
        jump,
        midair,
        landing,
        won,
        lost
    } [SerializeField] OnionState state;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();

        waddleVec = new Vector2(waddleSpeed, 0);
    }

    private void FixedUpdate()
    {
        setAnalogInput();
        EvaluateJumpBuffer();

        if (onGround != CheckIfGrounded()) // weather the player is grounded has changed
        {
            onGround = !onGround;
            anim.SetBool("Grounded", onGround);
        }

        if (state == OnionState.idle)
        {
            if (!onGround)
                SlippedOffFloor();
            else if (bufferedJump)
                JumpSquat();
            else if (analogInput.x != 0)
                SetStateWaddle();
            else
                Idle();
        }
        else if (state == OnionState.waddle)
        {
            if (!onGround)
                SlippedOffFloor();
            else if (bufferedJump)
                JumpSquat();
            else if (analogInput.x != 0)
                Waddle((int)analogInput.x);
            else
                SetStateIdle();
        }
        else if (state == OnionState.jump || state == OnionState.landing)
        {
            if (!onGround) // if the player slipped off ledge during jump or landing animation
                SlippedOffFloor();
            else if (analogInput.x != 0)
                body.linearVelocity = new Vector2(waddleSpeed * analogInput.x / 2, body.linearVelocityY);

        }
        else if (state == OnionState.midair)
        {
            if (onGround)
                LandOnGround();
            else
            {
                if (action && airStallTimer > 0)
                    AirStall();
                else if (!action)
                    airStallTimer = 0;
                if (analogInput.x != 0)
                    AirDrift((int)analogInput.x);
            }
        }
    }

    void Idle()
    {
        if (!onGround)
            SlippedOffFloor();
        else if (!closeEnough(body.linearVelocity, Vector2.zero, 0.1f))
            body.linearVelocity = Vector2.SmoothDamp(body.linearVelocity, Vector2.zero, ref vel, timeToReachMaxSpeed);
    }

    public void SetStateIdle()
    {
        state = OnionState.idle;
        anim.SetBool("Waddle", false);
    }

    private void Waddle(int dir)
    {
        body.linearVelocity = Vector2.SmoothDamp(body.linearVelocity, dir * waddleVec, ref vel, timeToReachMaxSpeed);
    }

    void SetStateWaddle()
    {
        state = OnionState.waddle;
        anim.SetBool("Waddle", true);
    }

    void JumpSquat()
    {
        state = OnionState.jump;
        anim.SetTrigger("Jump");
        bufferedJump = false;
        airStallTimer = airStallMaxTime;
    }

    void JumpOffGround() // called during jump/jumpsquat animation
    {
        body.linearVelocity = new Vector2(body.linearVelocityX, initialJumpForce);
    }

    void BufferJump(InputAction.CallbackContext context)
    {
        bufferedJump = true;
        jumpBufferTimer = jumpBufferWindow;
    }

    void EvaluateJumpBuffer()
    {
        if (jumpBufferTimer > 0)
            jumpBufferTimer -= Time.fixedDeltaTime;
        if (jumpBufferTimer <= 0)
            bufferedJump = false;
    }

    // The issue of remaining in midair is the first issue to crack, but also this air stall isn't working
    // potentially because airStallTimer doesn't seem to go down, so maybe this function isn't actually getting ran for whatever reason
    void AirStall()
    {
        body.AddForce(airStallForce * Vector2.up);
        airStallTimer -= Time.fixedDeltaTime;
    }

    void AirDrift(int dir)
    {
        float speedDif = (dir * airDriftMaxSpeed) - body.linearVelocityX;
        float drift = speedDif * airAccelRate;

        body.AddForce(drift * Vector2.right);
    }

    void LandOnGround()
    {
        state = OnionState.landing;
        anim.SetBool("Grounded", true);
        airStallTimer = 0;
    }

    void FinishLanding()
    {
        if (analogInput.x == 0)
            SetStateIdle();
        else
            SetStateWaddle();
    }

    void SlippedOffFloor()
    {
        anim.SetTrigger("Slipped");
        state = OnionState.midair;
        airStallTimer = 0;
    }

    bool CheckIfGrounded()
    {
        return Physics2D.BoxCast(transform.position, groundCheckBoxSize, 0, -transform.up, groundCheckOffset, groundLayer);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position - (transform.up * groundCheckOffset), groundCheckBoxSize);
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

        controls.Player.Action.performed += BufferJump;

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

        controls.Player.Action.performed -= BufferJump;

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

    bool closeEnough(Vector2 p1, Vector2 p2, float maxDiff)
    {
        return Mathf.Sqrt(((p1.x - p2.x) * (p1.x - p2.x)) + ((p1.y - p2.y) * (p1.y - p2.y))) <= maxDiff;
    }
}
