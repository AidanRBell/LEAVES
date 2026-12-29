using UnityEngine;
using UnityEngine.UIElements;

public class Sweeper : MonoBehaviour
{
    [SerializeField] MinigameManager minigameManager;

    [SerializeField] int sweepsNeeded = 10;
    int sweepsDone = 0;

    Rigidbody2D body;
    
    Animator anim; 

    PlayerControls controls;
    bool left, right, up, down, action;
    Vector2 analogInput = Vector2.zero;
    Vector2 currAnalog;
    Vector2 downLeft, downRight;

    void Start()
    {
        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();

        currAnalog = Vector2.left;

        downLeft = new Vector2(-1, -1);
        downRight = new Vector2(1, -1);

        Debug.Log("sweepsDone = " + sweepsDone);
    }

    
    enum SweepState // numbers correspond to the animation
    {
        left, // Dir = 0
        down, // Dir = 1
        right, // Dir = 2
        won, // TurnipState = 1
        lost // TurnipState = -1
    } [SerializeField] SweepState state;

    void Update()
    {
        setAnalogInput();

        if (!currAnalog.Equals(analogInput) && state != SweepState.won && state != SweepState.lost) // player has inputted a new direction AND game is still in play
            VerifyNewInput();
    }


    /**
     * setXInput()
     * if currAnalog != analogInput AND (state != won OR lost)
     *      if state = left:
     *          if analogInput = down:
     *              NextState(down)
     *      if state = down:
     *          if analogInput = down-right OR right
     *              NextState(right)
     *      if (state = right)
     *          if analogInput = left OR down-left
     *              NextState(left)
     * 
     * if sweepsDone = sweepsNeeded:
     *      state = won
     *      
     * Add a function to MinigameManager called NotifyParties() which uses a SerializedField of MinigameManagerMessengers
     * to which then inform all objects of the scene that the minigame has been won or lost.
     */



    void VerifyNewInput()
    {
        if (state == SweepState.left && analogInput.Equals(Vector2.down))
            NextState('d');
        else if (state == SweepState.down && (analogInput.Equals(Vector2.right) || analogInput.Equals(downRight)))
            NextState('r');
        else if (state == SweepState.right && (analogInput.Equals(Vector2.left) || analogInput.Equals(downLeft)))
            NextState('l');

    }

    void NextState(char dir)
    {
        if (dir == 'l')
        {
            //parentAnim.SetInteger("Dir", 0); // 0 = left
            currAnalog = Vector2.left;
            state = SweepState.left;
        }
        else if (dir == 'd')
        {
            //parentAnim.SetInteger("Dir", 1); // 1 = down
            currAnalog = Vector2.down;
            state = SweepState.down;
        }
        else if (dir == 'r')
        {
            //parentAnim.SetInteger("Dir", 2); // 2 = right
            currAnalog = Vector2.right;
            state = SweepState.right;

            Sweep();
        }
    }

    void Sweep()
    {
        sweepsDone++;

        Debug.Log("sweepsDone = " + sweepsDone);

        // Cause objects on ground to be swept to the right?

        if (sweepsDone >= sweepsNeeded)
        {
            Debug.Log("PERFORMED ALL SWEEPS");

            state = SweepState.won;
            //parentAnim.SetInteger("TurnipState", 1);

            if (minigameManager != null)
                minigameManager.WinCondition();
        }
    }

    public void GameOver()
    {
        state = SweepState.lost;
        anim.SetInteger("TurnipState", -1);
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
