using Unity.Mathematics;
using UnityEditor.ShaderKeywordFilter;
using UnityEngine;
using UnityEngine.UIElements;


/**
 * 
 * NOTE TO AIDAN:
 *      - You can see the stems behind the head, particularly while retreating
 *      - The next lightbulb needs to spawn
 */


public class Snapper : MonoBehaviour
{
    public float lowestPosY, highestPosY;
    public GameObject[] stems;
    [SerializeField] private Transform head_transform;

    Rigidbody2D body;

    PlayerControls controls;
    bool left, right, up, down, action, pause;
    Vector2 analogInput = Vector2.zero;

    [SerializeField] private float waddleVelocity;

    [SerializeField] private float extendSpeed, retractSpeed;
    bool extendingStem = false, retractingStem = false;

    [SerializeField] private Animator headAnim, legsAnim;

    [SerializeField] GameObject[] lightbulbs;
    [SerializeField] int bulbsInstalled = 0;

    [SerializeField] MinigameManager minigameManager;

    private void Start()
    {
        body = GetComponent<Rigidbody2D>();

    }

    private void OnEnable()
    {
        enableControls();
    }

    private void OnDisable()
    {
        disableControls();
    }


    private void FixedUpdate()
    {
        setAnalogInput();

        legsAnim.SetFloat("Velocity", Mathf.Abs(body.linearVelocityX));

        int numOfStems = howManyStems();

        for (int i = 0; i < stems.Length; i++)
        {
            if (i < numOfStems)
                stems[i].SetActive(true);
            else
                stems[i].SetActive(false);
        }

        Waddle(analogInput.x);

        if (action && canExtendStem())
        {
            ExtendStem();
        }
        else if (head_transform.position.y + 2 >= highestPosY)
        {
            retractingStem = true;
        }

        if (extendingStem && !action)
        {
            retractingStem = true;
            //BiteDown();
            RetractStem();
        }

        if (retractingStem)
        {
            if (head_transform.position.y + 2 <= lowestPosY)
            {
                retractingStem = false;
                headAnim.SetBool("MouthOpen", false);
                lightbulbs[bulbsInstalled].SetActive(false);
            }
            else
                RetractStem();
        }
    }

    private int howManyStems()
    {
        float headPos = head_transform.position.y + 2f;
        float headIntervalSize = (highestPosY - lowestPosY) / stems.Length;
        float nextInterval = lowestPosY + 0.01f;

        for (int i = 0; i < stems.Length; i++)
        {
            if (headPos <= nextInterval)
                return i;
            nextInterval += headIntervalSize;
        }

        return stems.Length;
    }

    private void ExtendStem()
    {
        extendingStem = true;
        headAnim.SetBool("MouthOpen", true);
        head_transform.position += new Vector3(0, extendSpeed * Time.deltaTime, 0);
        lightbulbs[bulbsInstalled].SetActive(true);
    }

    private void RetractStem()
    {
        extendingStem = false;
        head_transform.position -= new Vector3(0, retractSpeed * Time.deltaTime, 0);
    }

    private void Waddle(float dir)
    {
        if (dir == 0) return;
        else if (dir > 0)
        {
            body.linearVelocity = new Vector2(waddleVelocity, 0);
        }
        else
        {
            body.linearVelocity = new Vector2(-waddleVelocity, 0);
        }
    }

    public void InstallBulb() {
        
        headAnim.SetTrigger("FlappyAhhMouth");

        lightbulbs[bulbsInstalled].GetComponent<Animator>().SetBool("Light", true); // turn isOn the lightbulb

        bulbsInstalled++;

        if (bulbsInstalled == 3)
            minigameManager.WinCondition();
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

        controls.Player.Pause.performed += ctx => pause = true;
        controls.Player.Pause.canceled += ctx => pause = false;

        //controls.Huff.JumpSquat.performed += JumpSquat;
        //controls.Huff.JumpSquat.performed += ctx => jumpHeld = true;
        //controls.Huff.JumpSquat.canceled += ctx => jumpHeld = false;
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

        controls.Player.Pause.performed -= ctx => pause = true;
        controls.Player.Pause.canceled -= ctx => pause = false;

        controls.Disable();
    }

    private bool canExtendStem()
    {
        return (!retractingStem && head_transform.position.y + 2 < highestPosY);
    }
}