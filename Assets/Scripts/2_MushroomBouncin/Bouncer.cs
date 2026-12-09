using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bouncer : MonoBehaviour
{
    public float waddleVelocity; 

    Rigidbody2D body;
    Animator anim;

    PlayerControls controls;
    bool left, right, up, down, action, pause;
    Vector2 analogInput = Vector2.zero;

    bool goingIntoFlop = false, inFlop = false;

    public GameObject bouncingHitbox;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();

        bouncingHitbox.SetActive(false);    
    }

    private void OnEnable()
    {
        enableControls();
    }

    private void OnDisable()
    {
        disableControls();
    }

    private void Update()
    {
        setAnalogInput();

        flipSprite();

        anim.SetFloat("Velocity", Mathf.Abs(body.linearVelocityX));
        anim.SetBool("UnflopToWaddle", left || right);

        bouncingHitbox.SetActive(inFlop);
        //Debug.Log(inFlop);
    }

    private void FixedUpdate()
    {
        Waddle(analogInput.x);
    }

    private void Waddle(float dir)
    {
        if (dir == 0 || goingIntoFlop || inFlop)
            return;
        else if (dir > 0) // waddle right
        {
            body.linearVelocity = new Vector2(waddleVelocity, 0);
        }
        else
        {
            body.linearVelocity = new Vector2(-waddleVelocity, 0);
        }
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

        controls.Player.Action.performed += Flop;
        controls.Player.Action.canceled += Unflop;

        controls.Player.Pause.performed += ctx => pause = true;
        controls.Player.Pause.canceled += ctx => pause = false;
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

        controls.Player.Pause.performed -= ctx => pause = true;
        controls.Player.Pause.canceled -= ctx => pause = false;

        controls.Player.Action.performed -= Flop;
        controls.Player.Action.canceled -= Unflop;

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

    // WORKS BUT HIS PIVOT POINT IS OFF
    private void flipSprite()
    {
        if (analogInput.x > 0)
            GetComponent<SpriteRenderer>().flipX = false;
        else if (analogInput.x < 0)
            GetComponent<SpriteRenderer>().flipX = true;
    }

    private void Flop(InputAction.CallbackContext context)
    {
        goingIntoFlop = true;
        anim.SetTrigger("Flop");
    }
    
    private void Unflop(InputAction.CallbackContext context)
    {
        goingIntoFlop = false;
        inFlop = false;
        anim.SetTrigger("Unflop");
    }

    private bool animWaddle()
    {
        return !goingIntoFlop && !inFlop && (left || right);
    }

    private void nowInFlop()
    {
        goingIntoFlop = false;
        inFlop = true;
    }

    private void nowOutOfFlop()
    {
        inFlop = false;
    }

}
