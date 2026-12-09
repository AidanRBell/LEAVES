using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

// !!! there should be some more stalling if action is held


public class Parker : MonoBehaviour
{
    PlayerControls controls;
    bool action = false;

    Rigidbody2D body;

    [SerializeField] float maxHeight = 0f;
    private Vector2 maxHeightDest, refVel;
    [SerializeField] float smoothTime = 1f;
    bool descending = false, onGround = false, hit = false;

    //public LayerMask stageLayer, obstacleLayer;
    public int stageLayer = 6, obstacleLayer = 17;

    private void OnEnable()
    {
        maxHeightDest = new Vector2(transform.position.x, maxHeight);
        body = GetComponent<Rigidbody2D>();
        enableControls();
    }

    private void OnDisable()
    {
        disableControls();
    }

    private void Update()
    {
        // DONT KEEP
        maxHeightDest = new Vector2(transform.position.x, maxHeight);


        Debug.Log("Descending: " + descending + ", OnGround: " + onGround);
        if (action && !descending)
        {
            transform.position = Vector2.SmoothDamp(transform.position, maxHeightDest, ref refVel, smoothTime);
        }
        if (transform.position.y >= 2.6f // maxHeight
                || (!action && !onGround && !descending))
        {
            descending = true;
            body.linearVelocity = new Vector2(0, -1f);
        }

        if (onGround)
            descending = false;
    }

    private void enableControls()
    {
        controls = new PlayerControls();
        controls.Enable();

        controls.Player.Action.performed += ctx => action = true;
        controls.Player.Action.canceled += ctx => action = false;
    }

    private void disableControls()
    {
        controls.Player.Action.performed -= ctx => action = true;
        controls.Player.Action.canceled -= ctx => action = false;

        controls.Disable();
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == stageLayer && !onGround)
            onGround = true;
        else if (collision.gameObject.layer == obstacleLayer && !hit)
            HitObstacle();
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.layer == stageLayer && onGround)
            onGround = false;
    }

    void HitObstacle()
    {

    }

}
