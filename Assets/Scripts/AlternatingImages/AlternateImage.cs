using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.UI;

public class AlternateImage : MonoBehaviour
{
    [SerializeField] Sprite[] sprites;
    [SerializeField] float alternateTime, startDelay = 0;

    [SerializeField] bool TESTING = false;

    Image image;

    float timer = 0f;
    int currSprite = 0;

    Queue<int> sIndexes;

    void Start()
    {
        sIndexes = new Queue<int>();

        if (startDelay > 0) timer = startDelay;
        else timer = alternateTime;

        image = GetComponent<Image>();
        image.sprite = sprites[currSprite];
    }

    void Update()
    {
        if (timer <= 0f)
        {
            timer = alternateTime;

            currSprite = newSpriteID();
            image.sprite = sprites[currSprite];
        }
        else
        {
            timer -= Time.fixedDeltaTime;
        }
    }

    int newSpriteID()
    {
        if (sIndexes.Count == 0)
            sIndexes = newRandomOrder(0,sprites.Length-1);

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
}
