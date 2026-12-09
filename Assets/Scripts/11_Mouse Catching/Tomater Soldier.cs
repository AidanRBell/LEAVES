using UnityEngine;

public class TomaterSoldier : MonoBehaviour
{
    Animator anim;
    [SerializeField] Wall wall;
    [SerializeField] MouseManager mouseManager;
    [SerializeField] MouseDetector[] detectors;

    [SerializeField] int breakDir = 0; // 0 = default, 1 = tl, 2 = tr, 3 = bl, 4 = br
    bool caughtMice;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void Fire(int dir)
    {
        breakDir = dir;
        anim.SetInteger("Dir", dir);
        anim.SetTrigger("FIRE");
    }

    public void HitWall(int breakDir)
    {
        wall.BreakWall(breakDir);
        mouseManager.FreezeMice();
        
        caughtMice = detectors[breakDir - 1].DetectThoseFuckingRats();
        mouseManager.DetectedMice(caughtMice);
    }
}
