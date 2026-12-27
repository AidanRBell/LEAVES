using UnityEngine;
using UnityEngine.InputSystem;

public class Parker2 : MonoBehaviour
{
    [SerializeField] Poco poco;
    [SerializeField] GameObject fishingRod;
    [SerializeField] MinigameManager minigameManager;
    [TagSelector] [SerializeField] string obstacleHitboxTag;
    

    PlayerControls controls;
    bool action = false;

    Rigidbody2D body;
    
    Animator anim;
    [SerializeField] Animator pocoAnim;

    public float jumpForce; // minimum jump force
    public float airStallForce, maxAirStallTime;
    private float airStallTimer;

    bool onGround = false,
         hit = false;

    public int stageLayer = 6, obstacleLayer = 17;

    Vector2 startingPos;

    private void OnEnable()
    {
        startingPos = transform.position;
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        enableControls();
    }

    private void OnDisable()
    {
        disableControls();
    }

    private void FixedUpdate()
    {
        if (onGround)
            airStallTimer = maxAirStallTime;
        else
        {
            if (action && airStallTimer > 0)
                AirStall();
        }

        anim.SetBool("OnGround", onGround);
        pocoAnim.SetBool("OnGround", onGround);
    }

    private void enableControls()
    {
        controls = new PlayerControls();
        controls.Enable();

        controls.Player.Action.performed += Jump;
        controls.Player.Action.performed += ctx => action = true;
        controls.Player.Action.canceled += ctx => action = false;
    }

    private void disableControls()
    {
        controls.Player.Action.performed -= Jump;
        controls.Player.Action.performed -= ctx => action = true;
        controls.Player.Action.canceled -= ctx => action = false;

        controls.Disable();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == stageLayer && !onGround)
            onGround = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == obstacleHitboxTag && !hit)
            HitObstacle(collision.transform);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.layer == stageLayer && onGround)
            onGround = false;
    }

    void HitObstacle(Transform obj)
    {
        float diff = transform.position.y - startingPos.y;
        poco.getHit(body.linearVelocity.y, diff);

        fishingRod.SetActive(true);
        minigameManager.LoseCondition();

        body.gravityScale = 0;
        body.mass = 0.1f;
        body.constraints &= ~RigidbodyConstraints2D.FreezePositionX;

        transform.SetParent(obj);
        anim.SetTrigger("Hit");
    }

    void Jump(InputAction.CallbackContext context)
    {
        if (onGround && !hit)
        {
            anim.SetTrigger("JumpSquat");
            pocoAnim.SetTrigger("JumpSquat");
        }
    }

    public void JumpOffGround()
    {
        body.linearVelocity = new Vector2(0, jumpForce);
    }

    void AirStall()
    {
        body.AddForce(new Vector2(0,airStallForce));
        airStallTimer -= Time.fixedDeltaTime;
    }
}
