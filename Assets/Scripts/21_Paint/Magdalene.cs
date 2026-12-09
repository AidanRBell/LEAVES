using UnityEngine;
using System.Collections.Generic;

public class Magdalene : MonoBehaviour
{
    [SerializeField] float
        fallSpeed,
        flySpeed,
        smoothTime = 0.5f;

    float rot;
    Vector2 vel;

    Rigidbody2D body;
    Animator anim;
    [SerializeField] Animator pedalsAnim;

    [SerializeField] Transform paintBrush;

    PlayerControls controls;
    bool left, right, up, down;
    Vector2 analogInput = Vector2.zero;

    Vector2 dirMoving = Vector2.zero;
    Vector2 desiredSpeed = Vector2.zero;
    float desiredRotation = 0f;

    [SerializeField] PaintTrail trail;

    enum MagState
    {
        flying,
        won,
        lost
    } MagState state;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();

        Collider2D col = GetComponent<Collider2D>();
        Collider2D brushCol = paintBrush.GetComponent<Collider2D>();
        if (col != null && brushCol != null)
            Physics2D.IgnoreCollision(col, brushCol, true);
    }

    private void FixedUpdate()
    {
        setAnalogInput();

        if (state == MagState.flying)
        {
            Fly();
            DrawPaint();
        }
    }

    void Fly()
    {
        if (!dirMoving.Equals(analogInput)) // player input has changed
        {
            dirMoving = analogInput;
            desiredSpeed =getSpeedFromInput();
            desiredRotation = getRotationFromInput();
        }

        body.SetRotation(Mathf.SmoothDamp(body.rotation, desiredRotation, ref rot, smoothTime));
        body.linearVelocity = Vector2.SmoothDamp(body.linearVelocity, desiredSpeed, ref vel, smoothTime);
    }

    void DrawPaint()
    {
        
    }

    void setPedalsAnimationSpeed(float speed)
    {
        pedalsAnim.speed = speed;
    }

    bool PlayerIsInputingFly()
    {
        return (analogInput.y == 1 || (analogInput.y == 0 && analogInput.x != 0));
    }

    float getRotationFromInput()
    {
        int x = (int) analogInput.x, y = (int) analogInput.y;

        if (x == 0)
            return 0f;
        if (y == 0)
            return -x * 90f;
        return -x * 45f;
    }

    Vector2 getSpeedFromInput()
    {
        int x = (int) analogInput.x, y = (int) analogInput.y;

        if (y == -1) // [-1,{-1,0,1}]
            return new Vector2(x * flySpeed/2, fallSpeed);
            
        if (y == 0)
        {
            if (x == 0)
                return new Vector2(0, fallSpeed);
            
            return new Vector2(x * flySpeed, 0);
        }
        
        return new Vector2(x, y).normalized * flySpeed;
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
}


/** OLD PAINT TRAIL CODE
 * 
 * VARIABLES:
 * [SerializeField] LineRenderer trail;
   [SerializeField] float minTrailDist;
   List<Vector3> trailPoints;
 * 
 * START()
 * trail.useWorldSpace = true;
    trailPoints = new List<Vector3>();
    trailPoints.Add(paintBrushTip.position);
    trailPoints.Add(paintBrushTip.position);

    trail.positionCount = 2;
    trail.SetPositions(trailPoints.ToArray());
 * 
 * DRAWPAINT()
 * Vector3 curr = paintBrushTip.position;
    Vector3 anchor = trailPoints[trailPoints.Count - 2];
    Vector3 dir = curr - anchor;
    float dist = dir.magnitude;

    while (dist >= minTrailDist)
    {
        anchor += dir.normalized * minTrailDist;

        trailPoints[trailPoints.Count - 1] = anchor;

        trailPoints.Add(anchor);

        dir = curr - anchor;
        dist = dir.magnitude;
    }

    trailPoints[trailPoints.Count - 1] = curr;

    trail.positionCount = trailPoints.Count;
    trail.SetPositions(trailPoints.ToArray());


    //if (Vector3.Distance(lastPos,currPos) >= minTrailDist)
    //{
    //    trail.positionCount++;
    //    trail.SetPosition(trail.positionCount-1, currPos);
    //    //trail.Simplify(minTrailDist * 0.8f);

    //    lastPos = currPos;
    //}
 */