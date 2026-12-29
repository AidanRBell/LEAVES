using UnityEngine;

public class Paddy : MonoBehaviour
{
    public float cookLevel; // 0 = raw, 1 = half way, 2 = perfect, 3 = burnt
    int scl; // = simplified cook level
    public float cookSpeed;
    public bool keepCooking = true;

    public bool TESTING;
    //bool followSpatula = false;

    Animator anim;
    int currAnimCookLevel; // stores the current value for Animations: Cook Level
                           // used to update parentAnim only if it's cook val isn't up to date

    Transform spatula = null;

    Vector3 worldPos;


    void Start()
    {
        worldPos = transform.position;
        anim = GetComponent<Animator>();
        currAnimCookLevel = (int)Mathf.Floor(cookLevel);
        anim.SetInteger("CookLevel", currAnimCookLevel);
    }

    void Update()
    {
        //if (DEVELOPING_MINIGAME) Debug.Log(cookLevel);

        if (keepCooking)
        {
            if (cookLevel >= 3)
            {
                stopCooking();
                cookLevel = 3;
            }
            else
                cookLevel += cookSpeed * Time.deltaTime;

            scl = (int)Mathf.Floor(cookLevel);

            if (scl != currAnimCookLevel) // updates Animator isOn the cook level IF it has changed
            {
                anim.SetInteger("CookLevel", scl);
                currAnimCookLevel = scl;
            }
        }
    }

    public int Flip()
    {
        getSCL();

        if (scl >= 2) // if paddy is perfect or burnt
        {
            stopCooking();
            cookLevel = currAnimCookLevel;
        }

        anim.SetInteger("CookLevel", scl);
        anim.SetTrigger("Flip");
        return currAnimCookLevel;
    }

    public int getSCL()
    {
        scl = (int) Mathf.Floor(cookLevel);
        return scl;
    }

    public void Jumpscare()
    {
        keepCooking = false;
        GetComponent<SpriteRenderer>().sortingOrder = 5; // bring patty to front-most layer
        anim.SetInteger("CookLevel", 3);
        anim.SetTrigger("Flip");
    }

    public void stopCooking()
    {
        keepCooking = false;
    }

    public void continueCooking()
    {
        keepCooking = true;
    }

    // PLATING FUNCTIONS

    //public void startPlating(Transform spatula)
    //{
    //    stopCooking();
    //    cookLevel = 4;

    //    this.spatula = spatula;
    //    followSpatula = true;

    //    //transform.SetParent(spatula, true);
    //    //transform.position = spatula.position;
    //}

    //public void endPlating()
    //{
    //    this.spatula = null;
    //    followSpatula = false;

    //    //worldPos = transform.position;
    //    //transform.SetParent(spatula, true);
    //    //transform.position = worldPos;
    //}


    //private void FixedUpdate()
    //{
    //    if (followSpatula)
    //    {
    //        transform.position = spatula.position;
    //    }
    //}

}
