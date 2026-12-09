using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Duey : MonoBehaviour
{
    PlayerControls controls;
    bool left, right, pause;
    Vector2 analogInput = Vector2.zero;

    [SerializeField] GameObject Top, Middle, Bottom;
    public LayerMask clothesLayer;

    public float smoothTime = 1.5f;

    public float topXOffset = 1.5f,
                 midXOffset = 0.75f;

    /** Destination Coordinates for:
            Top: Left-most, Right-most, Center (Default)
            Middle: Left-most, Right-most, Center (Default)
    */
    Vector2 topLeftDest, topRightDest, topCenterDest, midLeftDest, midRightDest, midCenterDest;

    private Vector2 topCurrVel, midCurrVel;

    void Start()
    {
        float initialX = Top.transform.position.x;
        float topY = Top.transform.position.y;
        float midY = Middle.transform.position.y;

        topLeftDest = new Vector2(initialX - topXOffset, topY);
        topRightDest = new Vector2(initialX + topXOffset, topY);
        topCenterDest = new Vector2 (initialX, topY);

        midLeftDest = new Vector2(initialX - midXOffset, midY);
        midRightDest = new Vector2(initialX + midXOffset, midY);
        midCenterDest = new Vector2 (initialX, midY);

    }

    // Update is called once per frame
    void Update()
    {
        setAnalogInput();

        Shift((int) analogInput.x);
    }

    void Shift(int dir)
    {
        if (dir == -1) // Player is holding left
        {
            Vector3 topDesiredPos = Vector2.SmoothDamp(Top.transform.position, topLeftDest, ref topCurrVel, smoothTime);
            Top.GetComponent<Rigidbody2D>().linearVelocity = (topDesiredPos - Top.transform.position) / Time.deltaTime;

            Vector3 middleDesiredPosition = Vector2.SmoothDamp(Middle.transform.position, midLeftDest, ref midCurrVel, smoothTime);
            Middle.GetComponent<Rigidbody2D>().linearVelocity = (middleDesiredPosition - Middle.transform.position) / Time.deltaTime;

            //Top.transform.position = Vector2.SmoothDamp(Top.transform.position, topLeftDest, ref topCurrVel, walkTime);
            //Middle.transform.position = Vector2.SmoothDamp(Middle.transform.position, midLeftDest, ref midCurrVel, walkTime);
        }
        else if (dir == 1) // Player is holding right
        {
            Vector3 topDesiredPos = Vector2.SmoothDamp(Top.transform.position, topRightDest, ref topCurrVel, smoothTime);
            Top.GetComponent<Rigidbody2D>().linearVelocity = (topDesiredPos - Top.transform.position) / Time.deltaTime;

            Vector3 middleDesiredPosition = Vector2.SmoothDamp(Middle.transform.position, midRightDest, ref midCurrVel, smoothTime);
            Middle.GetComponent<Rigidbody2D>().linearVelocity = (middleDesiredPosition - Middle.transform.position) / Time.deltaTime;

            //Top.transform.position = Vector2.SmoothDamp(Top.transform.position, topRightDest, ref topCurrVel, walkTime);
            //Middle.transform.position = Vector2.SmoothDamp(Middle.transform.position, midRightDest, ref midCurrVel, walkTime);
        }
        else // (moveDir == 0): Player is not holding any thing (shift to center)
        {
            Vector3 topDesiredPos = Vector2.SmoothDamp(Top.transform.position, topCenterDest, ref topCurrVel, smoothTime);
            Top.GetComponent<Rigidbody2D>().linearVelocity = (topDesiredPos - Top.transform.position) / Time.deltaTime;

            Vector3 middleDesiredPosition = Vector2.SmoothDamp(Middle.transform.position, midCenterDest, ref midCurrVel, smoothTime);
            Middle.GetComponent<Rigidbody2D>().linearVelocity = (middleDesiredPosition - Middle.transform.position) / Time.deltaTime;

            //Top.transform.position = Vector2.SmoothDamp(Top.transform.position, topCenterDest, ref topCurrVel, walkTime);
            //Middle.transform.position = Vector2.SmoothDamp(Middle.transform.position, topCenterDest, ref midCurrVel, walkTime);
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

        controls.Player.Pause.performed += ctx => pause = true;
        controls.Player.Pause.canceled += ctx => pause = false;
    }

    private void disableControls()
    {
        controls.Player.Left.performed -= ctx => left = true;
        controls.Player.Left.canceled -= ctx => left = false;

        controls.Player.Right.performed -= ctx => right = true;
        controls.Player.Right.canceled -= ctx => right = false;

        controls.Player.Pause.performed -= ctx => pause = true;
        controls.Player.Pause.canceled -= ctx => pause = false;

        controls.Disable();
    }

    void setAnalogInput()
    {
        float x = 0, y = 0;

        if (right) x++;
        if (left) x--;

        analogInput = new Vector2(x, y);
    }
}
