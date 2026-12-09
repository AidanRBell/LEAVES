using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class CH1L1 : MonoBehaviour
{
    [SerializeField] float moveSpeed;

    [SerializeField] Transform armCanon, shootPoint;
    [SerializeField] Laser[] lasers;
    [SerializeField] float laserSpeed, laserCooldown;
    Queue<Laser> laserQueue;
    [SerializeField] float laserTimer = 0f; // unserialize
    float armCanonAngle = 999;

    [SerializeField] Animation[] wheelAnims;
    float prevMoveDir = 0;

    Rigidbody2D body;

    PlayerControls controls;
    bool left, right, up, down, action;
    Vector2 analogInput = Vector2.zero;



    enum State
    {
        idle,
        moving,
        won,
        lost
    } State state;

    void Start()
    {
        state = State.idle;

        body = GetComponent<Rigidbody2D>();

        laserQueue = new Queue<Laser>();

        for (int i = 0; i < lasers.Length; i++)
        {
            laserQueue.Enqueue(lasers[i]);

            lasers[i].id = i;
            lasers[i].gameObject.SetActive(false);
        }
    }

    private void FixedUpdate()
    {
        setAnalogInput();

        if (state == State.idle || state == State.moving)
        {
            SetArmCanonAngle();

            // Moving
            Move();
            if (analogInput.x != 0)
                state = State.moving;
            else
                state = State.idle;

            if (laserTimer > laserCooldown)
                laserTimer = laserCooldown;
            else if (laserTimer < laserCooldown)
                laserTimer += Time.deltaTime;


            // Shooting
            //if (laserTimer > laserCooldown)
            //    laserTimer = laserCooldown;
            //else if (laserTimer < laserCooldown)
            //    laserTimer += Time.fixedDeltaTime;

            if (action && laserTimer == laserCooldown && getArmAngle() != -135)
                ShootLaser();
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

    void Move()
    {
        state = State.moving;

        body.linearVelocity = new Vector2(analogInput.x * moveSpeed, 0);

        if (prevMoveDir != analogInput.x)
        {
            foreach (Animation wheel in wheelAnims)
            {
                wheel["Wheel"].speed = analogInput.x;
                wheel.Play();
            }
            //frontWheelAnim["Wheel"].speed = analogInput.x;
            //backWheelAnim.speed = analogInput.x;

            prevMoveDir = analogInput.x;
        }

    }

    void ShootLaser()
    {
        laserTimer = 0f;
        
        Laser l = laserQueue.Dequeue();

        if (l == null) return;

        l.gameObject.SetActive(true);
        l.Shoot(shootPoint.position, analogInput.normalized, laserSpeed);
    }

    public void GetHit()
    {
        // minigameManager.LoseCondition();
    }

    void SetArmCanonAngle()
    {
        float a = getArmAngle();

        if (armCanonAngle == a)
            return;

        armCanon.transform.rotation = Quaternion.Euler(0,0,a);
    }

    public void LaserConcluded(int id)
    {
        laserQueue.Enqueue(lasers[id]);
        
        lasers[id].gameObject.SetActive(false);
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

    float getArmAngle()
    {
        if (analogInput.y == 1 || (analogInput.y == 0 && analogInput.x != 0)) // if angle is left right, or aims upwards
            return Mathf.Atan2(analogInput.y, analogInput.x) * Mathf.Rad2Deg;
        
        return -135f;
    }
}
