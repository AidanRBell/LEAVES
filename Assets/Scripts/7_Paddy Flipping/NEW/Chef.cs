using Mono.Cecil.Cil;
using System.Collections.Generic;
using UnityEngine;

public class Chef : MonoBehaviour
{
    [SerializeField] Griddle griddle;
    [SerializeField] Transform spatulaPoint;
    [SerializeField] Vector2 spatulaDetectBoxSize;
    [SerializeField] GameObject plate;
    [SerializeField] Vector2 platePos, returnPos;
    [SerializeField] float armSpeed, scalingSpeed, platingTime, returningTime;
    [SerializeField] float maxSize, minSize;
    
    [SerializeField] Food foodBeingHeld;
    [SerializeField] List<Food> potentialFoods;

    //Vector3 maxSizeVec;
    Vector3 scalingSpeedVec;


    public LayerMask griddleLayer;

    PlayerControls controls;
    Animator anim;
    Rigidbody2D body;
    bool left, right, up, down, action;
    Vector2 analogInput = Vector2.zero;

    Vector2 boundaryDetectionBox;
    Vector2 vel1;
    Vector3 vel2;

    enum ArmState
    {
        raised,
        raising,
        lowered,
        lowering,
        movingToPlate,
        movingFromPlate,
        gameEnd
    } [SerializeField] ArmState state;

    private void Start()
    {
        potentialFoods = new List<Food>();

        //maxSizeVec = new Vector3(maxSize, maxSize, maxSize);
        scalingSpeedVec = Vector3.one * scalingSpeed;

        boundaryDetectionBox = new Vector2(0.1f, 0.1f);

        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();

        state = ArmState.lowered;
        foodBeingHeld = null;
    }

    private void FixedUpdate()
    {
        setAnalogInput();

        if (state == ArmState.raised)
        {
            if (!action)
                LowerSpatula();

            MoveArm();
        }
        else if (state == ArmState.raising || state == ArmState.lowering)
        {
            if (action) RaiseSpatula();
            else LowerSpatula();

            MoveArm();
        }
        else if (state == ArmState.lowered)
        {
            if (action)
            {
                PickUpFood();
                RaiseSpatula();
            }

            MoveArm();
        }
        else if (state == ArmState.movingToPlate)
        {
            if (closeEnough(transform.position, platePos, 0.05f))
                PlateFood();
            else
                MoveToPlate();
        }
        else if (state == ArmState.movingFromPlate)
        {
            if (closeEnough(transform.position, returnPos, 0.05f))
                ReturnedToGriddle();
            else
                MoveFromPlate();
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        // if chef arm collides with the left border, is fully raised, and is holding perfectly cooked food => plate the food
        if (griddle.IsLeftBorder(collision.gameObject) && state == ArmState.raised && foodBeingHeld != null && foodBeingHeld.cookLevel == 2)
            state = ArmState.movingToPlate;
    }

    void MoveArm()
    {
        body.linearVelocity = analogInput.normalized * armSpeed * 10 * Time.fixedDeltaTime;
        
        if (foodBeingHeld != null)
            foodBeingHeld.UpdatePosition(spatulaPoint.transform.position);
    }

    void RaiseSpatula()
    {
        state = ArmState.raising;

        transform.localScale += scalingSpeedVec * Time.fixedDeltaTime;

        if (transform.localScale.x >= maxSize)
        {
            transform.localScale = Vector3.one * maxSize;
            state = ArmState.raised;
        }

        if (foodBeingHeld != null)
            foodBeingHeld.UpdateScale(transform.localScale.x);
    }

    void LowerSpatula()
    {
        state = ArmState.lowering;

        transform.localScale -= scalingSpeedVec * Time.fixedDeltaTime;

        if (transform.localScale.x <= 1)
        {
            transform.localScale = Vector3.one;
            state = ArmState.lowered;
            if (foodBeingHeld != null)
            {
                foodBeingHeld.UpdateScale(transform.localScale.x);
                foodBeingHeld.PutOnGriddle();
                foodBeingHeld = null;
            }
        }
        else if (foodBeingHeld != null) // looks unnecessary, but it accounts for updating the scale of the spatula when it's not at minimum size
            foodBeingHeld.UpdateScale(transform.localScale.x);
    }

    void PickUpFood()
    {
        foodBeingHeld = ClosestPotentialFood();

        if (foodBeingHeld != null)
            foodBeingHeld.PickUpFood(spatulaPoint.position);
    }

    void ReturnedToGriddle()
    {
        griddle.ToggleBorders(true);
        state = ArmState.lowered;
    }


    public void OverlappingFood(Food food)
    {
        potentialFoods.Add(food);
    }

    public void NoLongerOverlappingFood(int foodID)
    {
        foreach (Food f in potentialFoods)
        {
            if (f.id == foodID)
            {
                potentialFoods.Remove(f);
                return;
            }
        }
    }

    Food ClosestPotentialFood()
    {
        if (potentialFoods.Count == 0) return null;
        else if (potentialFoods.Count == 1) return potentialFoods[0];

        Food closest = null;
        float closestDist = 1000; // arbitrarily large number

        foreach (Food f in potentialFoods)
        {
            float dist = DistanceBetweenPoints(f.transform.position, spatulaPoint.position);
            if (dist < closestDist)
            {
                closest = f;
                closestDist = dist;
            }
        }

        return closest;
    }

    void PlateFood()
    {
        griddle.ToggleBorders(false);

        foodBeingHeld.Plate();
        foodBeingHeld = null;
        state = ArmState.movingFromPlate;
    }

    void MoveToPlate()
    {
        transform.position = Vector2.SmoothDamp(transform.position, platePos, ref vel1, platingTime * Time.fixedDeltaTime);
        foodBeingHeld.UpdatePosition(spatulaPoint.position);
        
        transform.localScale = Vector3.SmoothDamp(transform.localScale, Vector3.one, ref vel2, platingTime * Time.fixedDeltaTime);
        foodBeingHeld.UpdateScale(transform.localScale.x);
    }

    void MoveFromPlate()
    {
        transform.position = Vector2.SmoothDamp(transform.position, returnPos, ref vel1, returningTime * Time.fixedDeltaTime);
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

    float DistanceBetweenPoints(Vector2 p1, Vector2 p2)
    {
        return Mathf.Sqrt(((p1.x - p2.x) * (p1.x - p2.x)) + ((p1.y - p2.y) * (p1.y - p2.y)));
    }

    bool closeEnough(Vector2 p1, Vector2 p2, float maxDiff)
    { 
        return Mathf.Sqrt(((p1.x - p2.x) * (p1.x - p2.x)) + ((p1.y - p2.y) * (p1.y - p2.y))) <= maxDiff;
    }


}



    // DONT KEEP
    //private void OnDrawGizmosSelected()
    //{
    //    Gizmos.color = Color.red;

    //    Matrix4x4 m = Gizmos.matrix;
    //    Gizmos.matrix = Matrix4x4.TRS(
    //        spatulaPoint.transform.position,
    //        Quaternion.Euler(0, 0, 0),
    //        Vector3.one
    //    );

    //    Gizmos.DrawWireCube(Vector3.zero, spatulaDetectBoxSize);

    //    Gizmos.matrix = m;
    //}

    //void PickUpFood()
    //{
    //    Collider2D[] foods = Physics2D.OverlapBoxAll(spatulaPoint.transform.position, spatulaDetectBoxSize, 0f, foodLayer);

    //    if (foods.Length < 1) return;
    //    else if (foods.Length == 1)
    //        foodBeingHeld = foods[0].GetComponent<Food>();
    //    else // determine which food is closer to the spatula point
    //    {
    //        int closestID = 0;
    //        float closestDist = 1000f;
    //        int i = 0;

    //        foreach (Collider2D food in foods)
    //        {
    //            float d = DistanceBetweenPoints(food.transform.position, spatulaPoint.transform.position);
    //            if (d < closestDist)
    //            {
    //                closestID = i;
    //                closestDist = d;
    //            }
    //            i++;
    //        }

    //        foodBeingHeld = foods[closestID].GetComponent<Food>();
    //    }
    //}
