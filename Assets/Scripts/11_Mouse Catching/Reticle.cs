using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Reticle : MonoBehaviour
{
    [SerializeField] TomaterSoldier tomaterSoldier;
    [SerializeField] GameObject center, border;
    [SerializeField] float centerSmoothTime, borderSmoothTime;

    // for these 0 = tl, etc.
    [SerializeField] PolygonCollider2D[] detectionBoxes; 
    [SerializeField] Vector2[] points;


    public int reticleDir = 0; // 0 = center, 1 = TL, 2 = TR, 3 = BL, 4 = BR
    bool moving;
    Vector2 vel;



    PlayerControls controls;
    bool left, right, up, down, action;
    Vector2 analogInput = Vector2.zero;

    bool hasFired = false;

    private void FixedUpdate()
    {
        if (!hasFired)
        {
            determineReticleDir();

            if (moving && !hasFired)
                MoveTo(reticleDir);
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

        controls.Player.Action.performed += FireTomater;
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

        controls.Player.Action.performed -= FireTomater;

        controls.Disable();
    }

    private void OnEnable()
    {
        enableControls();
    }

    private void OnDisable()
    {
        disableControls();
    }

    void determineReticleDir()
    {
        int x = 0, y = 0;

        if (right) x++;
        if (left) x--;
        if (up) y++;
        if (down) y--;

        Vector2 newAnalog = new Vector2(x, y);

        if (analogInput.Equals(newAnalog)) return; // no change
        else
        {
            analogInput = newAnalog;

            int i = dirToInt(x,y);

            if (i > 0) SetNewTarget(i); // new input is a different corner, so we set the direction to it
            else if (i == -1)
            {
                Vector2 currDir = intToDir(reticleDir);

                if (newAnalog.x == 0) // y = -1 or 1
                    currDir = new Vector2(currDir.x, newAnalog.y);
                else if (newAnalog.y == 0) // x = -1 or 1
                    currDir = new Vector2(newAnalog.x, currDir.y);

                SetNewTarget(dirToInt((int) currDir.x, (int) currDir.y));
            }
        }
    }

    void SetNewTarget(int dir)
    {
        reticleDir = dir;
        moving = true;
    }

    void MoveTo(int dir)
    {
        if (dir < 1 || dir > 4)
            return;

        center.transform.position = Vector2.SmoothDamp(center.transform.position, points[dir-1], ref vel, centerSmoothTime * Time.fixedDeltaTime);
        border.transform.position = Vector2.SmoothDamp(border.transform.position, points[dir-1], ref vel, borderSmoothTime * Time.fixedDeltaTime);

        if (closeEnough(border.transform.position, points[dir - 1], 0.01f))
            moving = false;
    }

    void FireTomater(InputAction.CallbackContext context)
    {
        if (reticleDir <= 0 || reticleDir > 4) {
            Debug.LogError($"Player Fired in Illegal Direction: {reticleDir}");
            return;
        }

        if (canFire())
        {
            hasFired = true;
            tomaterSoldier.Fire(reticleDir);
            center.SetActive(false);
            border.SetActive(false);
        }
    }

    int dirToInt(int x, int y)
    {
        if (x == 0 || y == 0)
        {
            if (x == y) return 0;
            else return -1;
        }
        else if (x > 0)
        {
            if (y > 0) return 2; // tr
            else return 4; // br
        }
        else // x < 0
        {
            if (y > 0) return 1; // tl
            else return 3; // bl
        }
    }

    Vector2 intToDir(int i)
    {
        if (i == 1) return new Vector2(-1, 1); // tl
        else if (i == 2) return new Vector2(1, 1); // tr
        else if (i == 3) return new Vector2(-1, -1); // bl
        else if (i == 4) return new Vector2(1, -1); // br

        return new Vector2(0, 0);
    }

    bool closeEnough(Vector2 v1, Vector2 v2, float maxDiff)
    {
        if (Mathf.Abs(v1.x - v2.x) > maxDiff)
            return false;
        if (Mathf.Abs(v1.y - v2.y) > maxDiff)
            return false;

        return true;
    }

    bool canFire()
    {
        return !(moving || hasFired); // canFire if reticle isn't slid and a tomato hasn't already been fired.
    }

}
