using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Tilemaps;

/**
 * CURRENT BUG: gulp will get stuck inside a lower cell and lot be able to move in a direction he should be able to go
 *      Solution 1: reimport the sprites so that the pivot is in the centre
 *          - this one seems like its not the issue though
 *      Solution 2: IDK but heres what I do know
 *          - when in this stuck state, the targetPos will change, but not targetCell
 *          - the Debug Logs from CanSlide and Bumping will print, but not FurthestSlideCell
 * 
 */

public class Gulp : MonoBehaviour
{
    [SerializeField] float slideSpeed;
    [SerializeField] Vector3Int currCell, targetCell;
    Vector3Int slideDir;
    [SerializeField] Vector2 targetPos;

    [SerializeField] SnowManager snow;
    [SerializeField] LayerMask collisionLayer, snowLayer;
    
    [SerializeField] Tilemap obstacleTilemap;

    Rigidbody2D body;
    Animator anim;

    PlayerControls controls;
    bool left, right, up, down, action;
    Vector3Int analogInput = Vector3Int.zero;

    enum GulpState
    {
        idle,
        sliding,
        bumped,
        won,
        lost
    } [SerializeField] GulpState state;

    void Start()
    {
        state = GulpState.idle;
        DisableTilemapCollision();

        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        SetCardinalAnalogInput();

        Vector3Int cellInhabiting = GetOurCurrentCell();
        if (!currCell.Equals(cellInhabiting))
        {
            //currCell = cellInhabiting;
            snow.RemoveSnowTile(cellInhabiting);
        }    

        if (state == GulpState.idle)
        {
            if (!analogInput.Equals(Vector3Int.zero))
            {
                if (CanSlide(analogInput))
                    Slide(analogInput);
                else
                    SetRotation(analogInput);
            }
        }
        else if (state == GulpState.sliding)
        {
            if (EnteredTargetCell())
                BumpIntoCollidable();
        }
    }

    private void Slide(Vector3Int dir)
    {
        state = GulpState.sliding;

        slideDir = dir;
        currCell = obstacleTilemap.WorldToCell(body.position);
        targetCell = FurthestSlideCell(currCell, dir);
        targetPos = targetPos = obstacleTilemap.GetCellCenterWorld(targetCell);

        body.linearVelocity = slideSpeed * (Vector3) dir;
        SetRotation(dir);
    }

    bool CanSlide(Vector3Int dir)
    {
        Vector3Int t = currCell + dir;
        //Debug.Log($"Checking if can slide: {t.ToString()} | {!obstacleTilemap.HasTile(t)}");

        return !obstacleTilemap.HasTile(t);
    }

    Vector3Int FurthestSlideCell(Vector3Int curr, Vector3Int dir)
    {
        Vector3Int target;
        for (int i = 0; i <= 8; i++)
        {
            target = curr + dir * i;
            if (obstacleTilemap.HasTile(target))
            {
                //Debug.Log($"Furthest point from curr {curr.ToString()} in direction {dir} is {target - dir}");
                return target - dir;
            }
        }

        return new Vector3Int(-1,-1,-1);
    }

    public void Spawn(Vector3Int cell)
    {
        if (cell.x < 0 || cell.x > 7 || cell.y < 0 || cell.y > 7)
        {
            Debug.LogError($"invalid spawn position:" + cell.ToString());
            cell = new Vector3Int(0, 0, 0);
        }

        transform.position = obstacleTilemap.GetCellCenterWorld(cell);
        currCell = cell;
    }

    void BumpIntoCollidable()
    {
        Debug.Log("bumped");

        body.linearVelocity = Vector2.zero;

        currCell = obstacleTilemap.WorldToCell(body.position);
        transform.position = obstacleTilemap.GetCellCenterWorld(currCell);
        
        targetCell = Vector3Int.zero;
        targetPos = Vector2.zero;
        slideDir = Vector3Int.zero;

        // anim.SetTrigger("Bumped");
        SetStateIdle(); // temporary!!
    }

    void SetStateIdle()
    {
        state = GulpState.idle;
    }

    void SetRotation(Vector3Int dir)
    {
        float r;

        if (dir.x == 1) r = -90;
        else if (dir.x == -1) r = 90;
        else if (dir.y == -1) r = 180;
        else r = 0;

        body.SetRotation(r);
    }

    bool EnteredTargetCell()
    {
        if (slideDir.x == 1 && transform.position.x > targetPos.x)
            return true;
        else if (slideDir.x == -1 && transform.position.x < targetPos.x)
            return true;
        else if (slideDir.y == 1 && transform.position.y > targetPos.y)
            return true;
        else if (slideDir.y == -1 && transform.position.y < targetPos.y)
            return true;

        return false;
    }

    Vector3Int GetOurCurrentCell() // returns the cell we are currently in
    {
        return obstacleTilemap.WorldToCell(transform.position);
    }

    void DisableTilemapCollision()
    {
        Collider2D col = GetComponent<Collider2D>();
        Collider2D tilemapCol = obstacleTilemap.GetComponent<TilemapCollider2D>();
        if (col != null && tilemapCol != null)
            Physics2D.IgnoreCollision(col, tilemapCol, true);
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

        controls.Disable();
    }

    // Only corresponds to up, down, left, right, or no input
    void SetCardinalAnalogInput()
    {
        int x = 0, y = 0;

        if (up) y++;
        else if (down) y--;
        else if (right) x++;
        else if (left) x--;

        analogInput = new Vector3Int(x, y, 0);
    }

    bool closeEnough(Vector2 p1, Vector2 p2, float maxDiff)
    {
        return Mathf.Sqrt(((p1.x - p2.x) * (p1.x - p2.x)) + ((p1.y - p2.y) * (p1.y - p2.y))) <= maxDiff;
    }
}
