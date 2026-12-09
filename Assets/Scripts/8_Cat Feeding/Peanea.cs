using Unity.VisualScripting;
using UnityEditor.ShaderKeywordFilter;
using UnityEngine;
using UnityEngine.InputSystem;

public class Peanea : MonoBehaviour
{
    [TagSelector] public string catFoodCan;

    [SerializeField] EndingManager endingManager;
    [SerializeField] Animator canAnim;

    PlayerControls controls;
    Rigidbody2D body;
    Animator anim;
    SpriteRenderer spriteRend;

    Vector2 vel;

    bool actionButton = false;
    [SerializeField] float hobbleSpeed, hobbleSlowth;
    bool hobbling = false;

    [SerializeField] Color squeezingHue;

    [SerializeField] int numSqueezesNeeded = 10;
    [SerializeField] int squeezesDone = 0; // unserialize
    [SerializeField] int squeezeLevel = 0; // unserialize

    bool punchingWithRight;

    enum PeaneaState
    {
        Caught,
        Hobbling,
        Squeezing,
        Win
    }
    [SerializeField] PeaneaState state; // unserialize

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRend = GetComponent<SpriteRenderer>();
        enableControls();

        state = PeaneaState.Hobbling;
    }

    private void OnDisable()
    {
        disableControls();
    }

    // Update is called once per frame
    void Update()
    {
        anim.SetBool("Punching", actionButton);
    }

    private void FixedUpdate()
    {
        if (!hobbling && body.linearVelocityX > 0.01f)
            body.linearVelocity = Vector2.zero;
    }

    // Called by Cashmere, checks if the player was slid / should lost
    // If player lost, bad ending is triggered.
    public bool CaughtLacking()
    {
        if ((state == PeaneaState.Hobbling && hobbling) || // if in hobbling phase and player is hobbling according to the animation
            (state == PeaneaState.Squeezing && actionButton)) // OR if in squeezing phase and player is pressing the action button
        { 
            // Game Over
            state = PeaneaState.Caught;
            endingManager.BadEnding();
            return true;
        }

        return false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (state != PeaneaState.Squeezing &&
            collision.gameObject.tag == catFoodCan)
        {
            state = PeaneaState.Squeezing;
            hobbling = false;
            anim.SetTrigger("Start Punching");

            //increaseSqueezeLevel();
        }
    }

    void ActionPressed (InputAction.CallbackContext context) // whenever player presses action
    {
        if (state == PeaneaState.Hobbling) // if in hobbling phase, call hobble animation
            anim.SetTrigger("Hobble");
        else if (state == PeaneaState.Squeezing)
            Squeeze();
    }

    void StartHobble() // called by parentAnim
    {
        hobbling = true;
        body.linearVelocity = new Vector2(hobbleSpeed, 0);
    }

    void EndHobble() // called by parentAnim
    {
        hobbling = false;
        body.linearVelocity = new Vector2(hobbleSlowth, 0);
    }

    private void enableControls()
    {
        controls = new PlayerControls();
        controls.Enable();

        controls.Player.Action.performed += ctx => actionButton = true;
        controls.Player.Action.canceled += ctx => actionButton = false;
        controls.Player.Action.performed += ActionPressed;
    }

    private void disableControls()
    {
        controls.Player.Action.performed -= ctx => actionButton = true;
        controls.Player.Action.canceled -= ctx => actionButton = false;
        controls.Player.Action.performed += ActionPressed;
        controls.Disable();
    }

    private void increaseSqueezeLevel()
    {
        squeezeLevel++;
        squeezesDone = 0;

        canAnim.SetInteger("Level", squeezeLevel);
        
        if (squeezeLevel >= 5)
        {
            state = PeaneaState.Win;
            endingManager.GoodEnding();
        }
    }

    public void Squeeze()
    {
        squeezesDone++;

        anim.SetBool("PunchingWithRight", punchingWithRight);
        punchingWithRight = !punchingWithRight;

        if (squeezesDone >= numSqueezesNeeded)
            increaseSqueezeLevel();
    }
}
