using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class CrawlyManager : MiddleMan
{
    [SerializeField] Crawly[] crawlies;

    [SerializeField] int[] numOfCrawliesPerDifficulty = new int[6];
    [SerializeField] float[] maxSpeedByDifficulty = new float[6];
    [SerializeField] float[] crawlTimeByDifficulty = new float[6];
    [SerializeField] float[] crawlDistByDifficulty = new float[6];

    bool[] isCrawlyLit = new bool[] { false, false, false };

    override public void setDifficulty(int diff)
    {
        difficulty = diff;

        int numOfCrawlies = numOfCrawliesPerDifficulty[diff];

        //public float crawlTime, maxCrawlSpeed, crawlDist;
        for (int i = 0; i < crawlies.Length; i++)
        {
            if (i >= numOfCrawlies)
                crawlies[i].gameObject.SetActive(false);
            else
            {
                crawlies[i].id = i;
                crawlies[i].maxCrawlSpeed = maxSpeedByDifficulty[diff];
                crawlies[i].crawlTime = crawlTimeByDifficulty[diff];
                crawlies[i].crawlDist = crawlDistByDifficulty[diff];
            
                crawlies[i].DelayedStart();
            }
        }
    }

    // NOT PROPERLY IMPLEMENTED YET
    public override void GameConcluded(bool won)
    {
        if (won)
        {

        }
        else
        {

        }
    }

    bool isEveryCrawlyLit()
    {
        for (int i = 0; i < crawlies.Length; i++)
            if (!isCrawlyLit[i])
                return false;
        
        return true;
    }

    public void CrawlyLitUp(int crawlyID)
    {
        isCrawlyLit[crawlyID] = true;

        if (isEveryCrawlyLit())
            minigameManager.WinCondition();
    }



}
