using UnityEngine;

public class StrawberryManager : MonoBehaviour
{
    [SerializeField] Strawberry[] strawberries;
    [SerializeField] float walkSpeed;
    [SerializeField] int numOfResumes;

    PlayerControls controls;
    bool left, right, up, down;
    Vector2 analogInput = Vector2.zero;

    enum GameState
    {
        playing,
        won,
        lost
    } GameState state;

    void Start()
    {
        state = GameState.playing;

        foreach (Strawberry berry in strawberries) // erm actually strawberries aren't actually berries
        {
            berry.walkSpeed = walkSpeed;
            berry.resumesLeft = numOfResumes;
        }
    }

    void FixedUpdate()
    {
        setAnalogInput();

        if (state == GameState.playing && holdingDirection())
        {
            foreach (Strawberry berry in strawberries)
                berry.Walk((int)analogInput.x, (int)analogInput.y);
        }

        Debug.Log($"Analog Input: ({analogInput.x},{analogInput.y})");
            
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

    // returns true if player is inputting any direction (!= (0,0))
    bool holdingDirection()
    {
        return analogInput.x != 0 || analogInput.y != 0;
    }
}
