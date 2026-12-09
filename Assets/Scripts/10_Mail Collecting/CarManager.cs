using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using Unity.VisualScripting;

public class CarManager : MonoBehaviour
{
    [SerializeField] Car[] cars;
    [SerializeField] float carSpeed = 10f;

    [SerializeField] Transform leftSpawnPoint, rightSpawnPoint;

    [SerializeField] float minWaitTime, maxWaitTime;

    Queue<Car> carQueue;

    float timer = 0;


    void Start()
    {
        initializeCars();
        randomizeCarQueue();
    }

    void FixedUpdate()
    {
        if (timer <= 0)
        {
            SpawnCar();
            timer = randomTimeInterval();
        }
        else
            timer -= Time.fixedDeltaTime;
    }

    void initializeCars()
    {
        int halfOfCarsCount = Mathf.CeilToInt(cars.Length / 2);

        for (int i = 0; i < halfOfCarsCount; i++) // initializing cars driving left
        {
            cars[i].id = i;
            cars[i].driveMovementVec = new Vector3(-carSpeed * Time.fixedDeltaTime, 0, 0);
            cars[i].drivingLeft = true;
            cars[i].spawnPos = leftSpawnPoint.position;
            cars[i].xCutoff = rightSpawnPoint.position.x;
            cars[i].GetComponent<SpriteRenderer>().sortingOrder = 1;
            cars[i].gameObject.SetActive(false);
        }
        for (int i = halfOfCarsCount; i < cars.Length; i++) // initializing cars driving right
        {
            cars[i].id = i;
            cars[i].driveMovementVec = new Vector3(carSpeed * Time.fixedDeltaTime, 0, 0);
            cars[i].drivingLeft = false;
            cars[i].spawnPos = rightSpawnPoint.position;
            cars[i].xCutoff = leftSpawnPoint.position.x;
            cars[i].transform.localScale = new Vector3(-1, 1, 1); // flips the x scale for just right driving cars
            cars[i].GetComponent<SpriteRenderer>().sortingOrder = 2;
            cars[i].gameObject.SetActive(false);
        }
    }

    void SpawnCar()
    {
        Car c = carQueue.Dequeue();
        c.gameObject.SetActive(true);
        c.Spawn();
    }

    public void DeactivateCar(int carID)
    {
        cars[carID].gameObject.SetActive(false);
        carQueue.Enqueue(cars[carID]);
    }

    float randomTimeInterval()
    {
        float t = Random.Range((int)minWaitTime * 10, (int)((maxWaitTime * 10) + 1));
        return t / 10;
    }

    // Do this logic for the obstacles in DOG WALKING
    void randomizeCarQueue()
    {
        int numOfCars = cars.Length;

        carQueue = new Queue<Car>();
        Queue<int> queue = new Queue<int>();

        for (int i = 0; i < numOfCars; i++)
        {
            int r = Random.Range(0, numOfCars);

            bool keepGoing = true;
            while (keepGoing)
            {
                if (queue.Contains(r))
                    r = (r + 1) % numOfCars;
                else
                    keepGoing = false;
            }

            queue.Enqueue(r);
            carQueue.Enqueue(cars[r]);
        }
    }

}
