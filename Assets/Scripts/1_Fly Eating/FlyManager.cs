using System.Collections;
using System.Linq.Expressions;
using UnityEngine;

public class FlyManager : MonoBehaviour
{
    public MinigameManager minigameManager;

    public GameObject[] flies;
    public Transform topLeftMax, bottomRightMax; // making a box where their highest point can be
    FlyRoute[] routes;
    public float minFlyDistance = 1.0f,
        flySpeed = 1;

    public float flyShrinkSpeed;

    public float aliveFliesCount;

    public struct FlyRoute
    {
        public Vector2 startPos, direction;
    }

    private void Start()
    {
        aliveFliesCount = flies.Length;
        routes = new FlyRoute[flies.Length];
        RandomizeFlyPositionAndDirection();    
    }

    private void Update()
    {
        if (aliveFliesCount <= 0)
            minigameManager.WinCondition();
    }

    void RandomizeFlyPositionAndDirection()
    {
        for (int i = 0; i < flies.Length; i++)
        {
            /** DETERMINING THIS FLY'S TRAJECTORY / SPEED */
            int trajX = Random.Range(0, 2), trajY = Random.Range(0, 2);
            if (trajX == 0)
                trajX = -1;
            if (trajY == 0)
                trajY = -1;

            int numerator = Random.Range(0, 5); // 1-4

            Vector2 newDir = new Vector2(trajX * (1 + (float) numerator / 4), trajY) * flySpeed; // WE COULD EASILY MAKE THIS SCALE WITH THE AMOUNT OF ROUNDS PLAYED
            flies[i].GetComponent<Fly>().direction = newDir;
            //Debug.Log($"[{i}] newDir: {newDir.x}, {newDir.y}");

            /** DETERMINING FLY'S SPAWN POSITION */
            int randX = -1, randY = -1; // spawn location values
            bool flag = false; // if the flag can stay up while 
            while (!flag)
            {
                flag = true;

                // Make randX and randY random values within their boundaryLayer
                randX = Random.Range((int)topLeftMax.position.x+1, (int)bottomRightMax.position.x);
                randY = Random.Range((int)topLeftMax.position.y+1, (int)bottomRightMax.position.y);

                // goes through each previous start positon and checks if the distance from it passes the threshold. If not, we raise the lower the flag, and we try some new random numbers.
                for (int j = 0; j < i; j++)
                {
                    float x = routes[j].startPos.x,
                        y = routes[j].startPos.y;

                    float difference = Mathf.Abs(Mathf.Sqrt((randX - (int)x) ^ 2 + (randY - (int)y) ^ 2));

                    if (difference <= minFlyDistance)
                    {
                        flag = false;
                        break;
                    }
                }
            }
            Vector2 newStartPos = new Vector2(randX, randY);
            routes[i].startPos = newStartPos;
            flies[i].GetComponent<Fly>().startPos = newStartPos;

            /** TELLING FLY ITS SHRINKING SPEED FOR WHEN THEY DIE */
            flies[i].GetComponent<Fly>().shrinkSpeed = flyShrinkSpeed;

            /** GIVING FLY ITS ID. It also signals to the fly we are done modifying it. */
            flies[i].GetComponent<Fly>().flyID = i;
        }
    }

    public int leftBoundary()
    {
        return (int) topLeftMax.position.x;
    }

    public int rightBoundary()
    {
        return (int)bottomRightMax.position.x;
    }

    public int upBoundary()
    {
        return (int)topLeftMax.position.y;
    }

    public int downBoundary()
    {
        return (int)bottomRightMax.position.y;
    }

    public void disableFly(int flyID)
    {
        flies[flyID].gameObject.SetActive(false);
    }

    public void considerFlyDead(int flyID)
    {
        aliveFliesCount--;
    }
}
