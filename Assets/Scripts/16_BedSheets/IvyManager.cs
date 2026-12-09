using UnityEditor.ShaderGraph;
using UnityEngine;

public class IvyManager : MonoBehaviour
{
    [SerializeField] Ivy[] ivies;
    [SerializeField] float walkSpeed, intervalTime;
    [SerializeField] Color darkGreen;

    [SerializeField] PolygonCollider2D bedSheetCollider;
    [SerializeField] LayerMask bedSheetLayer;
    
    Mesh mesh;
    [SerializeField] MeshFilter meshFilter;
    [SerializeField] MeshRenderer meshRend;
    int[] meshTriangles;
    Vector2[] meshUV;

    Vector2[] turnipPositions;
    Vector3[] turnipPositions_V3; // an essentially indentical array to above but used for mesh vertices


    Vector2[] bedCorners;
    [SerializeField] Bed bed;
    Vector2 overlapBoxSize;

    [SerializeField] int curr = 0;
    float timer;

    PlayerControls controls;
    bool left, right, up, down, action;
    Vector2 analogInput = Vector2.zero;

    enum IviesState
    {
        play,
        won,
        lost
    } IviesState state;

    private void Start()
    {
        state = IviesState.play;

        turnipPositions = new Vector2[4];
        turnipPositions_V3 = new Vector3[4];

        mesh = new Mesh();
        meshFilter.mesh = mesh;
        meshTriangles = new int[] { 0,1,2, 0,2,3 };
        meshUV = new Vector2[]
        {
            new Vector2(0, 1),
            new Vector2(1, 1),
            new Vector2(1, 0),
            new Vector2(0, 0)
        };

        overlapBoxSize = new Vector2(0.01f, 0.01f);
        bedCorners = bed.GetCornerCoordinates();

        float bedHighestPointY = bed.getHighestCollisionPointY();

        int x = 0;
        foreach (Ivy i in ivies)
        {
            i.StartUp();
            i.id = x;
            i.walkSpeed = walkSpeed;
            i.bedHighestPointY = bedHighestPointY;

            i.GetComponent<SpriteRenderer>().color = Color.green; // only keep while developing

            turnipPositions[x] = i.transform.position;
            turnipPositions_V3[x] = i.transform.position;

            x++;
        }

        UpdateBedSheet();

        curr = 3;
        NextIvy();
    }

    private void FixedUpdate()
    {
        setAnalogInput();

        if (state == IviesState.play)
        {
            if (timer <= 0)
            {
                if (bedIsCovered())
                    GameFinished(true);
                else
                    NextIvy();
            }
            else
            {
                timer -= Time.fixedDeltaTime;

                ivies[curr].Walk(analogInput);

                if (!analogInput.Equals(Vector2.zero))
                    UpdateBedSheet();
            }
        }
    }


    void NextIvy()
    {
        timer = intervalTime;

        int prev = curr;
        curr = (curr + 1) % ivies.Length;

        ivies[prev].EndInterval();
        ivies[prev].GetComponent<SpriteRenderer>().color = Color.green;

        ivies[curr].StartInterval();
        ivies[curr].GetComponent<SpriteRenderer>().color = Color.white;
    }

    private void UpdateBedSheet()
    {
        // updates turnip positions array and the bed sheet collider
        turnipPositions[curr] = ivies[curr].transform.position;
        bedSheetCollider.SetPath(0, turnipPositions);

        // update the bed sheet mesh
        turnipPositions_V3[curr] = ivies[curr].transform.position;
        mesh.vertices = turnipPositions_V3;
        mesh.triangles = meshTriangles;
        mesh.uv = meshUV;
        mesh.RecalculateBounds();
    }

    bool bedIsCovered()
    {
        foreach (Vector2 corner in bedCorners)
            if (!Physics2D.OverlapBox(corner, overlapBoxSize, 0f, bedSheetLayer))
                return false;

        return true;
    }

    void GameFinished(bool success)
    {
        Debug.Log("Bed is covered");
        state = IviesState.won;

        ivies[curr].EndInterval();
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

    float getHighestBedPointY()
    {
        float highest = -100;

        foreach (Vector2 point in bedCorners)
            if (point.y > highest)
                highest = point.y;

        return highest;
    }
}
