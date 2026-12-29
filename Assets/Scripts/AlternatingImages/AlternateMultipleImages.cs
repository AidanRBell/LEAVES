using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class AlternateMultipleImages : MonoBehaviour
{
    [SerializeField] GameObject[] parts;

    [SerializeField] int numOfSprites;

    [SerializeField] float alternateTime, startDelay = 0;

    [SerializeField] bool isOn = false;

    float timer = 0f;
    int currIndex = 0;

    Queue<int> sIndexes;

    void Start()
    {
        sIndexes = new Queue<int>();

        if (startDelay > 0) timer = startDelay;
        else timer = alternateTime;
    }

    void Update()
    {
        if (isOn)
        {
            if (timer <= 0f)
            {
                timer = alternateTime;

                currIndex = newSpriteID();
                UpdateParts();
            }
            else
            {
                timer -= Time.fixedDeltaTime;
            }
        }

    }

    int newSpriteID()
    {
        if (sIndexes.Count == 0)
            sIndexes = newRandomOrder(0, numOfSprites - 1);

        return sIndexes.Dequeue();
    }

    // typically 0 to queueCount - 1;
    Queue<int> newRandomOrder(int minIndex, int maxIndex)
    {
        Queue<int> qi = new Queue<int>();

        for (int i = minIndex; i <= maxIndex; i++)
        {
            int r = Random.Range(minIndex, maxIndex);
            bool keepGoing = true;

            while (keepGoing)
            {
                if (qi.Contains(r))
                    if (r == maxIndex) r = minIndex;
                    else r++;
                else
                    keepGoing = false;
            }

            qi.Enqueue(r);

            //if (DEVELOPING_MINIGAME) Debug.Log(r);
        }

        return qi;
    }

    void UpdateParts()
    {
        foreach (GameObject part in parts)
            part.GetComponent<AlternateMultipleImagePart>().SetSprite(currIndex);
    }

    void Activate(bool isActive)
    {
        if (isActive)
        {

        }
        else
        {

        }
    }
}
