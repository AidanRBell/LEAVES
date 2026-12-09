using UnityEditor.ShaderGraph;
using UnityEngine;

public class VentilationWind : MonoBehaviour
{
    
    AreaEffector2D areaEffector;
    float windDir = 90, windSpeed;

    PlayerControls controls;
    bool left, right, up, down, action;
    Vector2 analogInput = Vector2.zero;
    
    Animator anim;


    private void Start()
    {
        areaEffector = GetComponent<AreaEffector2D>();
        anim = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        setAnalogInput();
        areaEffector.forceAngle = AnalogInputToAngle();

        if (areaEffector.enabled != action)
            areaEffector.enabled = action;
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

    void setAnalogInput()
    {
        float x = 0, y = 0;

        if (right) x++;
        if (left) x--;

        if (up) y++;
        if (down) y--;

        analogInput = new Vector2(x, y);
    }

    // 0 = right
    // 90 = up
    float AnalogInputToAngle()
    {
        if (analogInput.x == 0 && analogInput.y == 0) return 90f;

        return Mathf.Atan2(analogInput.y, analogInput.x) * Mathf.Rad2Deg;
    }
}
