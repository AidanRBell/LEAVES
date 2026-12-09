using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Cursor : MonoBehaviour
{
    public float cursorSpeed;
    public Transform cursorPoint;
    public float radius = 1.0f;
    public LayerMask buttonLayer, screenLayer;

    PlayerControls controls;
    bool left, right, up, down, action, pause;
    Vector2 analogInput = Vector2.zero;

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

        controls.Player.Action.performed += Click;

        controls.Player.Pause.performed += ctx => pause = true;
        controls.Player.Pause.canceled += ctx => pause = false;
    }

    private void FixedUpdate()
    {
        //Debug.Log(SpatulaProjectedInBounds());

        setAnalogInput();

        MoveCursor();
        
    }

    private void Click(InputAction.CallbackContext context)
    {
        Collider2D buttonHit = Physics2D.OverlapCircle(cursorPoint.position, radius, buttonLayer);
        
        if (buttonHit != null)
            buttonHit.GetComponent<ScreenButton>().ButtonPressed();
    }

    //private void OnDrawGizmosSelected()
    //{
    //    Gizmos.color = Color.red;
    //    Gizmos.DrawWireSphere(cursorPoint.position, radius);
    //}


    private void MoveCursor()
    {
        if (analogInput.Equals(Vector2.zero) || !IsInBoundaries()) return;

        if (analogInput.x != 0 && analogInput.y != 0) // diagonal
        {
            float pythagoreansTax = Mathf.Sqrt(cursorSpeed * cursorSpeed);

            Debug.Log(pythagoreansTax);

            transform.position += new Vector3(analogInput.x * pythagoreansTax * Time.deltaTime, analogInput.y * pythagoreansTax * Time.deltaTime, 0);
        }
        else
            transform.position += new Vector3(analogInput.x * cursorSpeed * Time.deltaTime, analogInput.y * cursorSpeed * Time.deltaTime, 0);
    }

    private bool IsInBoundaries()
    {
        Vector2 projectedPoint = new Vector2(cursorPoint.position.x + analogInput.x * cursorSpeed * Time.deltaTime, cursorPoint.position.y + analogInput.y * cursorSpeed * Time.deltaTime);

        Collider2D screenBoundaries = Physics2D.OverlapCircle(projectedPoint, radius / 5, screenLayer);

        if (screenBoundaries != null) // cursor is projected to be within screen boundaryLayer
            return true;

        return false;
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

        controls.Player.Action.performed -= Click;

        controls.Player.Pause.performed -= ctx => pause = true;
        controls.Player.Pause.canceled -= ctx => pause = false;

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
