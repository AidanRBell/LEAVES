using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Splines;

public class PissManager : MonoBehaviour
{
    public int maxHealth;

    [SerializeField] SplineContainer splineCont;
    [SerializeField] PissDroplet[] droplets;
    [SerializeField] Sprite[] pissSprites; 

    List<PissDroplet> activeDroplets;

    private void Start()
    {
        InitializeDroplets();
    }

    void InitializeDroplets()
    {
        Spline spline = splineCont.Spline;
        List<int> takenPosIndices = new List<int>();

        int x = numOfDropletsSpawning(); 
        activeDroplets = new List<PissDroplet>();

        for (int i = 0; i < x; i++)
        {
            // setting random position on spline / toilet lid
            int pissPos = Random.Range(2, spline.Count-1); // [2,14]
            while (takenPosIndices.Contains(pissPos))
                pissPos = (pissPos + 7) % spline.Count;
            takenPosIndices.Add(pissPos);
            droplets[i].transform.position = (Vector3)spline[pissPos].Position + splineCont.transform.position;

            // setting a random sprite
            int spriteIndex = Random.Range(0, pissSprites.Length);
            droplets[i].GetComponent<SpriteRenderer>().sprite = pissSprites[spriteIndex];

            droplets[i].id = i;
            droplets[i].maxHealth = maxHealth;
            droplets[i].health = maxHealth;
            
            // set Droplet to random location on the circumfrence

            activeDroplets.Add(droplets[i]);
        }
    }

    int numOfDropletsSpawning()
    {
        return 3; // NOT FINAL: change to be dynamic based on level difficulty
    }

    public void PissGotScrubbed(int id)
    {
        droplets[id].gameObject.SetActive(false);

        activeDroplets.Remove(droplets[id]);

        if (activeDroplets.Count == 0)
        {
            // minigameManager.LoseCondition();
        }
    }
}
