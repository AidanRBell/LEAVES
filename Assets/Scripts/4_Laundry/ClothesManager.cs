using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;

public class ClothesManager : MonoBehaviour
{
    int collectedCount = 0;

    public Transform spawnPoint;
    public MinigameManager minigameManager;

    public GameObject[] clothes;
    int[] spawningObjs;

    public int inBetweenTime = 3,
               streak = -1,
               thresh = 15;
    int numOfSpawningClothes,
        clothesLeftToSpawn;

    float timer = 0;
    bool keepSpawning = true;


    private void Start()
    {
        numOfSpawningClothes = getSpawningClothesCount();
        clothesLeftToSpawn = numOfSpawningClothes;

        ChooseClothingToSpawn();

        SpawnClothing();
    }

    private void Update()
    {
        if (keepSpawning)
        {
            if (timer < inBetweenTime)
                timer += Time.deltaTime;
            else
            {
                SpawnClothing();
                timer = 0;
            }
        }
    }


    public void ClothingCollected()
    {
        collectedCount++;
        if (collectedCount == numOfSpawningClothes)
            minigameManager.WinCondition();
    }

    int getSpawningClothesCount()
    {
        if (streak == -1)
            streak = PlayerPrefs.GetInt("Streak");
        
        int n = (int)Mathf.Floor((float)streak / (float)thresh) + 1;
        
        if (n > 3) // Caps the number of clothes that can spawn
            n = 3;

        return n;
    }

    void ChooseClothingToSpawn()
    {
        spawningObjs = new int[numOfSpawningClothes];

        for (int i = 0; i < numOfSpawningClothes; i++) {
            int r = Random.Range(0, clothes.Length);
            while (IntArrayContains(spawningObjs, r)) //  if this clothing item is already set to spawn, find another one
                r = Random.Range(0, clothes.Length);
            spawningObjs[i] = r;
        }
    }

    private void SpawnClothing()
    {
        int i = spawningObjs[clothesLeftToSpawn - 1]; // next clothing item to spawn

        clothes[i].SetActive(true); 
        clothes[i].transform.position = spawnPoint.position;
        
        clothesLeftToSpawn--;
        if (clothesLeftToSpawn == 0) // if we've spawned all the clothes set to spawn, the update loop can essentially return
            keepSpawning = false;
    }

    bool IntArrayContains(int[] arr, int i)
    {
        foreach (int c in arr)
            if (i == c)
                return true;
        return false;
    }

    public void ClothingOutOfBounds()
    {
        minigameManager.LoseCondition();
    }

}
