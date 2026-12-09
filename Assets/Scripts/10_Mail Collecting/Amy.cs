using Mono.Cecil.Cil;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class Amy : MonoBehaviour
{
    [SerializeField] MinigameManager minigameManager;

    bool collectedMail = false, facing = false, walkingLeft = true;
    public float walkTime;
    [SerializeField] int currPoint = 0, destPoint = -1; // 0 = start, 1 = lane1, 2 = lane2, 3 = mailBox
    [SerializeField] float idleWaitTime = 0.5f, bumpStunTime;
    [SerializeField] float timer;

    [SerializeField] LayerMask carLayer, frontOfCarLayer;
    [SerializeField] Transform[] points;

    Rigidbody2D body;
    Animator anim;

    PlayerControls controls;
    bool up, down;

    Vector3 temp, movementVec;

    bool hit = false, hitFromLeft, bumped = false;
    Car irresponsibleDriver;
    [SerializeField] Vector3 launchVec;

    enum AmyState
    {
        idle_startup,
        idle,
        walking,
        collecting,
        bumped,
        downed,
        hit,
        won
    }
    [SerializeField] AmyState state; 

    SpriteRenderer spriteRenderer;
    [SerializeField] Sprite bumped_away, bumped_away_mail, bumped_facing, bumped_facing_mail,
                            hit_away_fromLeft, hit_away_fromRight, hit_facing_fromLeft, hit_facing_fromRight,
                            idle_away, idle_away_mail, idle_facing, idle_facing_mail,
                            walkLeft_away, walkLeft_away_mail, walkLeft_facing, walkLeft_facing_mail,
                            walkRight_away, walkRight_away_mail, walkRight_facing, walkRight_facing_mail;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        state = AmyState.idle;
        irresponsibleDriver = null;

        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        anim.enabled = false;

        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sortingOrder = 3;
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
        if (state == AmyState.walking)
        {
            // move to point[dest]
            if (closeEnough(transform.position, points[destPoint].position, 0.05f))
                Arrived();
            else
                transform.position += movementVec;

            checkIfBumpedOrHit();
        }
        else if (state == AmyState.idle)
        {
            if (up) WalkTowards();
            else if (down) WalkBack();

            checkIfBumpedOrHit();
        }
        else if (state == AmyState.idle_startup)
        {
            if (timer > 0)
                timer -= Time.fixedDeltaTime;
            else
            {
                timer = -1;
                state = AmyState.idle;
            }

            checkIfBumpedOrHit();
        }
        else if (state == AmyState.hit)
        {
            transform.position += launchVec;
        }
        else if (state == AmyState.bumped)
        {
            if (closeEnough(transform.position, points[destPoint].position, 0.05f))
                Arrived();
            else
                transform.position += movementVec;

            checkIfBumpedOrHit();
        }
        else if (state == AmyState.downed)
        {
            if (timer > 0)
                timer -= Time.fixedDeltaTime;
            else
                GetBackUp();

            checkIfBumpedOrHit();
        }
    }

    void SetSprite()
    {
        /** 
         * isWalking
         * taking a step to the left or right
         * is/was hit
         * side being hit from
         * is bumped OR downed
         * is playing
         * is facing the camera
         * collecting mail => its own animation
         * won / dance => it's own animation
         */

        Sprite s = null;

        if (state == AmyState.walking)
        {
            if (facing)
            {
                if (walkingLeft)
                {
                    if (collectedMail)
                        s = walkLeft_facing_mail;
                    else
                        s = walkLeft_facing;
                }
                else
                {
                    if (collectedMail)
                        s = walkRight_facing_mail;
                    else
                        s = walkRight_facing;
                }
            }
            else
            {
                if (walkingLeft)
                {
                    if (collectedMail)
                        s = walkLeft_away_mail;
                    else
                        s = walkLeft_away;
                }
                else
                {
                    if (collectedMail)
                        s = walkRight_away_mail;
                    else
                        s = walkRight_away;
                }
            }
        }
        else if (state == AmyState.idle_startup || state == AmyState.idle)
        {
            if (facing)
            {
                if (collectedMail)
                    s = idle_facing_mail;
                else
                    s = idle_facing;
            }
            else
            {
                if (collectedMail)
                    s = idle_away_mail;
                else
                    s = idle_away;
            }
        }
        else if (state == AmyState.bumped || state == AmyState.downed)
        {
            if (facing)
            {
                if (collectedMail)
                    s = bumped_facing_mail;
                else
                    s = bumped_facing;
            }
            else
            {
                if (collectedMail)
                    s = bumped_away_mail;
                else
                    s = bumped_away;
            }
        }
        else if (state == AmyState.hit)
        {
            if (facing)
            {
                if (hitFromLeft)
                    s = hit_facing_fromLeft;
                else
                    s = hit_facing_fromRight;
            }
            else
            {
                if (hitFromLeft)
                    s = hit_away_fromLeft;
                else
                    s = hit_away_fromRight;
            }
        }

        spriteRenderer.sprite = s;
    }


    void WalkTowards(InputAction.CallbackContext context) { WalkTowards(); }
    void WalkBack(InputAction.CallbackContext context) { WalkBack(); }

    void WalkTowards()
    {
        if (state != AmyState.idle || timer > 0 || currPoint >= 3) return;

        destPoint = currPoint + 1;
        movementVec = (points[destPoint].position - points[currPoint].position) * Time.fixedDeltaTime / walkTime;
        
        state = AmyState.walking;
        facing = false;
        walkingLeft = destPoint % 2 == 1;

        spriteRenderer.sortingOrder -= 1;
        SetSprite();
    }

    void WalkBack()
    {
        if (state != AmyState.idle || timer > 0 || currPoint <= 0) return;

        destPoint = currPoint - 1;
        movementVec = (points[destPoint].position - points[currPoint].position) * Time.fixedDeltaTime / walkTime;

        state = AmyState.walking;
        facing = true;
        walkingLeft = destPoint % 2 == 1;

        spriteRenderer.sortingOrder += 1;
        SetSprite();
    }

    void Arrived() // point is the point we've arrived at, moveDir is the direction amy walked from
    {
        currPoint = destPoint;
        destPoint = -1;

        transform.position = points[currPoint].position;

        if (state == AmyState.walking)
        {
            state = AmyState.idle_startup;
            timer = idleWaitTime;

            if (currPoint == 3 && !collectedMail)
                CollectMail();
            else if (currPoint == 0 && collectedMail)
                CameBackWithMail();
            else
                SetSprite();

        }
        if (state == AmyState.bumped)
        {
            state = AmyState.downed;
            timer = bumpStunTime;
            SetSprite();
        }
    }

    void CollectMail()
    {
        state = AmyState.collecting;
        collectedMail = true;

        anim.enabled = true;
        anim.Play("CollectMail");
    }

    // called at the end of the Collect Mail animation
    public void DoneCollectingMail()
    {
        state = AmyState.idle;
        timer = -1;

        facing = true;

        anim.Play("neutral");
        anim.enabled = false;
        SetSprite();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((frontOfCarLayer & (1 << collision.gameObject.layer)) != 0)
        {
            hit = true;
            irresponsibleDriver = collision.gameObject.GetComponentInParent<Car>();
            Debug.Log("hit by " + irresponsibleDriver.gameObject.name);
        }
        if ((carLayer & (1 << collision.gameObject.layer)) != 0)
        {
            Debug.Log("bumped");
            bumped = true;
        }
    }
    void checkIfBumpedOrHit()
    {
        if (hit)
            HitByCar();
        else if (bumped)
            BumpedIntoCar();

        hit = false;
        bumped = false;
    }

    private void HitByCar()
    {
        //minigameManager.LoseCondition();

        if (irresponsibleDriver.drivingLeft) // hit from the right, getting launched left
        {
            launchVec = new Vector3(-launchVec.x, launchVec.y, launchVec.z) * Time.fixedDeltaTime;
        }
        else // hit from the left, getting launched right
        {
            launchVec *= Time.fixedDeltaTime;
        }

        state = AmyState.hit;
        SetSprite();
    }

    void BumpedIntoCar()
    {
        if (state == AmyState.hit) return;

        state = AmyState.bumped;

        int dir = (destPoint > currPoint) ? 1 : -1;

        // Swapping c and d
        int c = currPoint;
        currPoint = destPoint;
        destPoint = c;

        movementVec = new Vector3(-movementVec.x, -movementVec.y, 0);

        spriteRenderer.sortingOrder += dir;

        SetSprite();
    }

    void GetBackUp()
    {
        timer = -1;
        state = AmyState.idle;

        SetSprite();
    }


    void CameBackWithMail()
    {
        //minigameManager.WinCondition();
        state = AmyState.won;
        anim.enabled = true;
        anim.Play("Dance");
    }

    private void enableControls()
    {
        controls = new PlayerControls();
        controls.Enable();

        controls.Player.Up.performed += ctx => up = true;
        controls.Player.Up.canceled += ctx => up = false;
        controls.Player.Up.performed += WalkTowards;

        controls.Player.Down.performed += ctx => down = true;
        controls.Player.Down.canceled += ctx => down = false;
        controls.Player.Down.performed += WalkBack;
    }

    private void disableControls()
    {
        controls.Player.Up.performed -= ctx => up = true;
        controls.Player.Up.canceled -= ctx => up = false;
        controls.Player.Up.performed -= WalkTowards;

        controls.Player.Down.performed -= ctx => down = true;
        controls.Player.Down.canceled -= ctx => down = false;
        controls.Player.Down.performed -= WalkBack;

        controls.Disable();
    }

    bool closeEnough(Vector2 v1, Vector2 v2, float maxDiff)
    {
        if (Mathf.Abs(v1.x - v2.x) > maxDiff)
            return false;
        if (Mathf.Abs(v1.y - v2.y) > maxDiff)
            return false;

        return true;
    }

}
