using System.Collections.Generic;
using UnityEngine;

public class MoldManager : MonoBehaviour
{
    public int numOfEyes = 2;
    public int numOfCanons = 2;
    public float bulletSpeed, canonCoolDown, canonCoolDownVariance;
    public int eyeHealth;

    public MoldEye[] eyes;
    public MoldCanon[] canons;
    public MoldBullet[] bullets;
    public Sprite[] moldBulletSprites;

    List<MoldEye> activeEyes;
    List<MoldCanon> activeCanons;
    Queue<MoldBullet> bulletQueue;

    private void Start()
    {
        activeEyes = new List<MoldEye>();
        activeCanons = new List<MoldCanon>();
        bulletQueue = new Queue<MoldBullet>();

        /** SETING UP EYES, CANONS, AND BULLETS IDs, ACTIVITY (false), AND MORE */
        int id = 0;
        foreach (MoldBullet b in bullets)
        {
            b.id = id;
            id++;

            // assign random sprite
            int r = Random.Range(0, moldBulletSprites.Length);
            b.GetComponent<SpriteRenderer>().sprite = moldBulletSprites[r];

            b.gameObject.SetActive(false);
            bulletQueue.Enqueue(b);
        } id = 0;
        foreach (MoldEye e in eyes)
        {
            e.id = id;
            id++;

            e.gameObject.SetActive(false);
        } id = 0;
        foreach (MoldCanon c in canons)
        {
            c.id = id;
            id++;

            c.bulletSpeed = bulletSpeed;
            c.canonCoolDown = canonCoolDown;
            c.coolDownVariance = canonCoolDownVariance;

            c.gameObject.SetActive(false);
        }

        /** DETERMINING WHICH EYES & CANONS ARE ON/OFF */
        if (numOfEyes + numOfCanons > 5 || numOfEyes + numOfCanons <= 0)
        {
            numOfEyes = 2;
            numOfCanons = 3;
        }

        // listSize, minValue, maxValue => 5: {0 to sum of parameters-1}
        List<int> randomOrder = RandomOrderedList(numOfEyes + numOfCanons, 0, 4);

        for (int i = 0; i < numOfEyes; i++)
        {
            Debug.Log(randomOrder[0] + $", {i}");

            int x = randomOrder[i];

            eyes[x].health = eyeHealth;
            eyes[x].gameObject.SetActive(true);

            activeEyes.Add(eyes[x]);
        }
        for (int i = numOfEyes; i < numOfEyes + numOfCanons; i++)
        {
            int x = randomOrder[i];

            canons[x].gameObject.SetActive(true);
            canons[x].newCoolDown();
            canons[x].keepShooting = true;

            activeCanons.Add(canons[x]);
        }

    }

    public MoldBullet GetMoldBullet()
    {
        return bulletQueue.Dequeue();
    }

    public void MoldBulletConcluded(int id)
    {
        bullets[id].gameObject.SetActive(false);
        bulletQueue.Enqueue(bullets[id]);
    }

    public void EyeDied(int id) // more like EYE-D (ROFL COPTER)
    {
        activeEyes.Remove(eyes[id]);

        if (activeEyes.Count == 0)
        {
            Debug.Log("ALL EYES ELIMINATED (victory)");
            //minigameManager.WinCondition();
        }
    }

    public void DeactivateEye(int id)
    {
        eyes[id].gameObject.SetActive(false);
    }


    List<int> RandomOrderedList(int min, int max)
    {
        if (min >= max) return null;

        List<int> l = new List<int>();

        for (int i = 0; i < max-min+1; i++)
        {
            int r = Random.Range(min, max+1); // [0,max]

            bool keepGoing = true;
            while (keepGoing)
            {
                if (l.Contains(r))
                    if (r == max)
                        r = min;
                    else
                        r++;
                else keepGoing = false;
            }

            l.Add(r);
        }

        return l;
    }

    List<int> RandomOrderedList(int listSize, int min, int max)
    {
        if (min >= max || (listSize > max - min + 1))
        {
            Debug.LogError($"RandomOrderedList parameters are invalid: listSize={listSize}, min={min}, max={max}");
            return null;
        }

        List<int> l = new List<int>();

        for (int i = 0; i < listSize; i++)
        {
            int r = Random.Range(min, max + 1); // [0,max+1) = [0,max]

            bool keepGoing = true;
            while (keepGoing)
            {
                if (l.Contains(r))
                    if (r == max)
                        r = min;
                    else
                        r++;
                else keepGoing = false;
            }

            l.Add(r);
        }

        return l;
    }
}
