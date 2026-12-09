using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    bool keepGoing = true; // "does the game end?" flag

    public GameObject[] obstacles;
    [SerializeField] float leftBoundaryX;
    [SerializeField] float obstacleSpeed; // should scale with difficulty
    [SerializeField] float minWaitTime, maxWaitTime;

    float timer = 0;

    Coroutine c;
    private void Start()
    {
        // Adjust moveDurr and min max times based isOn difficulty

        for (int i = 0;  i < obstacles.Length; i++)
        {
            obstacles[i].SetActive(false); // turn each obstacle off
            obstacles[i].GetComponent<Obstacle>().initialize(i, leftBoundaryX, transform.position.x); // initialize obstacle
        }
    }

    private void Update()
    {
        if (timer <= 0)
        {
            SpawnObstacle();
            timer = randomInterval();
        }
        else
            timer -= Time.deltaTime;


    }

    float randomInterval()
    {
        float t = Random.Range((int) minWaitTime * 10, (int) ((maxWaitTime * 10) + 1) );
        return t / 10;
    }

    void SpawnObstacle()
    {
        int obstID = -1;
        
        if (allObstaclesAreMoving()) // shouldn't be the case, but if all are out, just pick a random one to despawn and spawn
            obstID = Random.Range(0, 5);
        else // pick a random obstacle that isn't slid
        {
            bool flag = true;
            while (flag) // loop to find a random obstacle ID that is not out
            {
                flag = false;
                obstID = Random.Range(0, 5); // randomly chosen obstacle ID in range {0,1,2,3,4}
                if (obstacles[obstID].GetComponent<Obstacle>().moving == true)
                    flag = true; // if obstacle is slid, continue loop
            }
        }

        obstacles[obstID].SetActive(true);
        obstacles[obstID].GetComponent<Obstacle>().spawn(obstacleSpeed);
    }

    public void deactivateObstacle(int id)
    {
        obstacles[id].SetActive(false);
    }

    bool allObstaclesAreMoving()
    {
        int outCount = 0;

        for (int i = 0; i < obstacles.Length; i++)
        {
            if (obstacles[i].GetComponent<Obstacle>().moving == true)
                outCount++;
        }

        return (outCount >= 5);
    }
}
