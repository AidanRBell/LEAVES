using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class ChefArm : MonoBehaviour
{
    public PaddyManager paddyManager;

    public float moveTime = 0.25f;
    // [0] [2] [4]
    // [1] [3] [5]
    public Vector2[] positions;
    int currPosIndex = 0;

    Vector2 vel;

    PlayerControls controls;
    Animator anim;

    bool left, right, up, down, action;

    enum ArmState
    {
        idle,
        moving,
        flipping,
        //plating,
        uncontrollable
    }

    ArmState state;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        state = ArmState.idle;
        paddyManager.setPaddyLayerOrder(currPosIndex, 2);
    }

    private void OnEnable()
    {
        enableControls();
    }

    private void OnDisable()
    {
        disableControls();
    }

    void Update()
    {
        if (state == ArmState.moving)
        {
            if (closeEnough(transform.position, positions[currPosIndex], 0.05f)) // if we've reached our position: luminated is now idle
                state = ArmState.idle;
            else // else: move to said position
                transform.position = Vector2.SmoothDamp(transform.position, positions[currPosIndex], ref vel, moveTime * Time.deltaTime);
        }
        
    }

    private void enableControls()
    {
        controls = new PlayerControls();
        controls.Enable();

        controls.Player.Left.performed += MoveLeft;
        controls.Player.Right.performed += MoveRight;
        controls.Player.Up.performed += MoveUp;
        controls.Player.Down.performed += MoveDown;
        controls.Player.Action.performed += Flip;
    }

    private void disableControls()
    {
        controls.Player.Left.performed -= MoveLeft;
        controls.Player.Right.performed -= MoveRight;
        controls.Player.Up.performed -= MoveUp;
        controls.Player.Down.performed -= MoveDown;
        controls.Player.Action.performed -= Flip;

        controls.Disable();
    }

    void Flip(InputAction.CallbackContext context)
    {
        if (state != ArmState.idle) return;

        int paddyLevel = paddyManager.FlipPaddy(currPosIndex);

        if (paddyLevel <= -1) // paddy is already plated.
            return; 
        else if (paddyLevel < 3) // paddy is raw, half-way, or perfectly cooked
        {
            state = ArmState.flipping;
            anim.SetTrigger("Flip");
        }
        else if (paddyLevel == 3) // paddy is burnt. Paddy manager does most of the work
            state = ArmState.uncontrollable;
        // if paddyLevel == 4: the paddy has already been plated, so nothing happens
    }

    void finishedFlip()
    {
        state = ArmState.idle;
    }

    void inFrontOfPaddy()
    { paddyManager.setPaddyLayerOrder(currPosIndex, 0); }

    void behindPaddy()
    { paddyManager.setPaddyLayerOrder(currPosIndex, 2); }

    bool closeEnough(Vector2 v1, Vector2 v2, float maxDiff)
    {
        if (Mathf.Abs(v1.x - v2.x) > maxDiff)
            return false;
        if (Mathf.Abs(v1.y - v2.y) > maxDiff)
            return false;

        return true;
    }

    void MoveLeft(InputAction.CallbackContext context) { Move('l'); }
    void MoveRight(InputAction.CallbackContext context) { Move('r'); }
    void MoveUp(InputAction.CallbackContext context) { Move('u'); }
    void MoveDown(InputAction.CallbackContext context) { Move('d'); }

    // [0] [2] [4]
    // [1] [3] [5]
    // u = up, d = down, l = left, r = right
    void Move(char dir) 
    {
        paddyManager.setPaddyLayerOrder(currPosIndex, 0); // makes previous patty appear behind the spatula.

        int offset = -100;

        if (state != ArmState.idle)
            return;
        switch (dir)
        {
            case 'u': // if player inputted "up": then if currPosIndex is an odd number (isOn the bottom row): currPosIndex -= 1
                if (!isEvenNumber(currPosIndex))
                    offset = -1;
                break;
            case 'd': // if player inputted "down": then if currPosIndex is an even number (isOn the top row): currPosIndex += 1
                if (isEvenNumber(currPosIndex))
                    offset = 1;
                break;
            case 'l': // if player inputted "left": then if currPosIndex != 0 or 1 (now a left-most patty): currPosIndex -= 2
                if (currPosIndex > 1)
                    offset = -2;
                break;
            case 'r':  // // if player inputted "right": then if currPosIndex != 4 or 5 (not a right-most patty): currPosIndex += 2
                if (currPosIndex < 4)
                    offset = 2;
                break;
        }

        if (offset > -100) // any of the if conditions were triggered
        {
            OffsetToPaddy(offset);
        }
    }

    void OffsetToPaddy(int offset)
    {
        currPosIndex += offset;
        state = ArmState.moving;
        behindPaddy();
    }

    bool isEvenNumber(int n)
    {
        float f = n;
        return (f % 2 == 0);
    }

    public void setUncontrollable()
    {
        state = ArmState.uncontrollable;
    }


    private void scrappedPlatingCode()
    {
        // was in update

        //if (luminated == ArmState.plating)
        //{
        //    if (movingTowardsPlate)
        //    {
        //        if (closeEnough(transform.position, platePos, 0.05f)) // if arm is close enough to the "plate" drop off the paddy
        //            dropOffPaddy();
        //        else // if slid towards the plate but not close enough, keep slid towards it
        //            transform.position = Vector2.SmoothDamp(transform.position, platePos, ref vel1, 1.5f * moveDurr* Time.deltaTime);
        //    }
        //    else // slid back to position
        //    {
        //        if (closeEnough(transform.position, positions[currPosIndex], 0.05f)) // if we've reached our position: luminated is now idle
        //        {
        //            movingTowardsPlate = true;
        //            luminated = ArmState.idle;
        //        }
        //        else // else: move to said position
        //            transform.position = Vector2.SmoothDamp(transform.position, positions[currPosIndex], ref vel1, 1.5f * moveDurr * Time.deltaTime);
        //    }
        //}

        // was in finishedFlip

        //if (waitingToPlate)
        //{
        //    waitingToPlate = false;
        //    luminated = ArmState.plating;
        //    movingTowardsPlate = true;
        //}
        //else
        //{
        //    luminated = ArmState.idle;
        //}
    }
}
