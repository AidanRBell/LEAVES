using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class CrawlyManager : MiddleMan
{
    [SerializeField] Crawly[] crawlies;
    [SerializeField] float[] crawlySpeedsByDifficulty = new float[6];

    public override void setDifficulty(int diff)
    {
        difficulty = diff;

        foreach (Crawly c in crawlies)
        {
            
        }
    }


}
