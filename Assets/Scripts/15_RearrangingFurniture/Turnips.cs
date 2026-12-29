using System.Runtime.InteropServices.WindowsRuntime;
using UnityEditor.ShaderGraph;
using UnityEngine;

public class Turnips : MonoBehaviour
{
    // the two turnip fellas and that sexy couch
    // turning clockwise means t2 is the anchor, and t1 for counterclockwise
    public Transform t1, t2, couch;
    public Transform[] couchVertices;
    Rigidbody2D couchBody;
    [SerializeField] float rotateSpeed, backwardSpeed;

    [SerializeField] LayerMask collidableLayers;

    [SerializeField] LayerMask targetLayer;
    Vector2 overlapBoxSize;

    bool checkedIfInTarget = false;

    Rigidbody2D body;
    Animator anim;

    PlayerControls controls;
    bool left, right, up, down, action;

    enum TurnipState
    {
        idle,
        clockwise,
        counterclockwise,
        backward,
        won,
        lost
    } [SerializeField] TurnipState state;

    private void Start()
    {
        state = TurnipState.idle;

        couchBody = couch.GetComponent<Rigidbody2D>();

        overlapBoxSize = new Vector2(0.01f, 0.01f);
    }

    private void FixedUpdate()
    {
        if (state == TurnipState.won || state == TurnipState.lost)
        {

        }
        else
        {
            if (down || (left && right))
                Backward();
            else if (left)
                RotateClockwise();
            else if (right)
                RotateCounterClockwise();
            else
                Idle();
        }
    }

    //clockwise means rotating with t2 as the anchor
    void Rotate()
    {
        if (checkedIfInTarget) checkedIfInTarget = false;

        if (state == TurnipState.clockwise) // t1 rotates around t2
        {
            float angleBefore = angleBetweenPoints(t2.position, couch.position);

            couch.RotateAround(t2.position, Vector3.back, rotateSpeed * Time.fixedDeltaTime);
            float angleAfter = angleBetweenPoints(t2.position, couch.position);

            t1.RotateAround(t2.position, Vector3.back, angleAfter - angleBefore);
        }
        else // counter clockwise: t2 rotates around t1
        {
            float angleBefore = angleBetweenPoints(t1.position, couch.position);

            couch.RotateAround(t1.position, Vector3.forward, rotateSpeed * Time.fixedDeltaTime);
            float angleAfter = angleBetweenPoints(t1.position, couch.position);

            t2.RotateAround(t1.position, Vector3.back, angleAfter - angleBefore); // note we use back instead of backward for a reason I don't get
        }
    }

    void RotateClockwise()
    {
        if (checkedIfInTarget) checkedIfInTarget = false;

        state = TurnipState.clockwise;

        float rotationAmount = rotateSpeed * Time.fixedDeltaTime;
        
        Vector2 pivot = t2.position;
        Vector2 rotatedOffset = Quaternion.Euler(0, 0, rotationAmount) * (couchBody.position - pivot);

        Vector2 targetPos = pivot + rotatedOffset;
        float targetRotation = couchBody.rotation + rotationAmount;

        couchBody.MovePositionAndRotation(targetPos, targetRotation);
    }

    void RotateCounterClockwise()
    {
        if (checkedIfInTarget) checkedIfInTarget = false;

        state = TurnipState.counterclockwise;

        float rotationAmount = -rotateSpeed * Time.fixedDeltaTime;

        Vector2 pivot = t1.position;
        Vector2 rotatedOffset = Quaternion.Euler(0, 0, rotationAmount) * (couchBody.position - pivot);

        Vector2 targetPos = pivot + rotatedOffset;
        float targetRotation = couchBody.rotation + rotationAmount;

        couchBody.MovePositionAndRotation(targetPos, targetRotation);
    }


    void Forward()
    {
        state = TurnipState.backward;

        if (checkedIfInTarget) checkedIfInTarget = false;

        Vector3 movementVec = couch.right * -backwardSpeed * Time.fixedDeltaTime;

        couchBody.MovePosition(couch.position + movementVec);
    }


    void Backward()
    {
        state = TurnipState.backward;

        if (checkedIfInTarget) checkedIfInTarget = false;

        Vector3 movementVec = couch.right * -backwardSpeed * Time.fixedDeltaTime;

        couchBody.MovePosition(couch.position + movementVec);
    }



    void Idle()
    {
        state = TurnipState.idle;
        couchBody.linearVelocity = Vector2.zero;

        if (!checkedIfInTarget)
        {
            if (CouchIsFullyInTarget())
            {
                Debug.Log("couch is in target");
                // minigameManager.WinCondition();
                state = TurnipState.won;
                checkedIfInTarget = true;
            }
        }
    }

    // checks if each of the corners of the couch are overlap with the targets trigger box
    bool CouchIsFullyInTarget()
    {
        foreach (Transform v in couchVertices)
            if (!Physics2D.OverlapBox(v.position, overlapBoxSize, 0f, targetLayer))
                return false;

        return true;
    }

    bool CouchIsColliding()
    {
        return couch.GetComponent<CapsuleCollider2D>().IsTouchingLayers(collidableLayers);
    }

    // Returns the angle between two points. Range is of [-180,180]
    private float angleBetweenPoints(Vector2 p1, Vector2 p2)
    {
        float diffX = (p1.x - p2.x),
              diffY = (p1.y - p2.y);
        return Mathf.Atan2(diffX, diffY) * Mathf.Rad2Deg;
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


    void OLDRotateClockwise()
    {
        if (checkedIfInTarget) checkedIfInTarget = false;

        state = TurnipState.clockwise;

        float rotationAmount = rotateSpeed * Time.fixedDeltaTime;

        Vector2 pivot = t2.position;
        Vector2 rotatedOffset = Quaternion.Euler(0, 0, rotationAmount) * (couchBody.position - pivot);

        Vector2 targetPos = pivot + rotatedOffset;
        float targetRotation = couchBody.rotation + rotationAmount;

        Vector2 couchPosSAVE = couchBody.position;
        float couchRotationSAVE = couchBody.rotation;

        couchBody.MovePositionAndRotation(targetPos, targetRotation);

        if (CouchIsColliding()) // if capsule collides with another object then restore position and rotation
            couchBody.MovePositionAndRotation(couchPosSAVE, couchRotationSAVE);
        else // adjust t1 to rotate by the same amount
        {
            float actualAngle = Vector2.SignedAngle(couchBody.position - pivot, targetPos - pivot);
            Vector2 t1Offset = Quaternion.Euler(0, 0, actualAngle) * ((Vector2)t1.position - pivot);
            t1.position = pivot + t1Offset;
        }

    }
}
