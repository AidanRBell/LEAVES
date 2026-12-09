using Mono.Cecil.Cil;
using UnityEngine;

public class Wall : MonoBehaviour
{
    [SerializeField] int breakDir = 0; // 0 = default, 1 = tl, 2 = tr, 3 = bl, 4 = br

    [SerializeField] WallPeicesManager[] peicesManagers; // 0 = tl, 1 = tr, 2 = bl, 3 = br
    
    [SerializeField] Sprite[] wallSprites; // 0 = default, 1 = tl, 2 = tr, 3 = bl, 4 = br
    SpriteRenderer spriteRenderer;

    public bool TESTING = false;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = wallSprites[0];
    }

    private void Update()
    {
        if (TESTING)
        {
            if (breakDir != 0) BreakWall(breakDir);
        }
    }

    public void BreakWall(int x, int y)
    {
        BreakWall(dirToInt(x, y));
    }

    public void BreakWall(int dir)
    {
        breakDir = dir;

        spriteRenderer.sprite = wallSprites[breakDir];
        peicesManagers[breakDir - 1].Break();

        if (TESTING) breakDir = 0;
    }

    int dirToInt(int x, int y)
    {
        if (x == 0)
        {
            if (y == 0) return 0;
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

}
