using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PaddyManager : MonoBehaviour
{
    public MinigameManager minigameManager;
    public GameObject[] paddies;
    public ChefArm chef;

    [SerializeField] int streak; //  in actual game with scaling, uncomment the first line of initializePatties()
    int X, // number of patties that can go off
        Y; // streak relative to the current X interval
    bool[] canGoOff = {false, false, false, false, false, false};
    bool[] alreadyPlated = {false, false, false, false, false, false};

    [SerializeField] int thresh; // threshhold for when to add another paddy
    [SerializeField] float s, // scaling factor applied to Y
                           CBase, // base cook moveDurr for patty that WILL go off
                           UBase, // base cook moveDurr for patty that WONT go off
                           CInitial, // initial level that all paddies going off will follow
                           UInitial, // initial level that all paddies NOT going off will follow
                           diff; // maximum difference less than or greater than the moveDurr that either of the Base's can vary

    bool gameFinished = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initializePaddies();
    }

    // Update is called once per frame
    void Update()
    {
        checkForBurntPaddies();
    }

    public int FlipPaddy(int paddyID)
    {
        if (alreadyPlated[paddyID]) return -1;

        int paddyCookLevel = paddies[paddyID].GetComponent<Paddy>().getSCL();

        if (paddyCookLevel == 3)
            return 3; // burnt paddy
        else if (paddyCookLevel == 2)
        {
            paddies[paddyID].GetComponent<Paddy>().Flip();
            alreadyPlated[paddyID] = true;

            if (checkWinCondition())
            {
                minigameManager.WinCondition();
                chef.setUncontrollable();
            }
        }
        else if (paddyCookLevel == 1 || paddyCookLevel == 0)
        {
            paddies[paddyID].GetComponent<Paddy>().Flip();
        }

        return paddyCookLevel;

    }

    public void setPaddyLayerOrder(int paddyID, int order)
    {
        paddies[paddyID].GetComponent<SpriteRenderer>().sortingOrder = order;
    }

    void checkForBurntPaddies()
    {
        foreach (GameObject paddy in paddies)
        {
            float cookLevel = paddy.GetComponent<Paddy>().cookLevel;
            if (cookLevel >= 3 && cookLevel < 4) // paddy is burnt
            {
                paddy.GetComponent<Paddy>().Jumpscare();

                chef.setUncontrollable();

                gameFinished = false;
                minigameManager.LoseCondition(); // maybe specify the amount of time to allow the jumpscare
            }
        }
    }

    bool checkWinCondition()
    {
        for (int i = 0; i < canGoOff.Length; i++)
            if (canGoOff[i] && !alreadyPlated[i])
                return false;

        return true;
    }

    /**
    * Variables: ^ means determined by player actions, * means calculated based off ^ and non-*
    *   ^  steak  = current streak
    *      thresh = threshold until another paddy that can go off is added
    *   *  X      = number of patties that can go off
    *   *  Y      = streak relative to the current X interval
    *      s      = scaling factor applied to Y
    *      CBase  = base cook moveDurr for patty that WILL go off
    *      UBase  = base cook moveDurr for patty that WONT go off
    *          // C > U
    *      diff   = maximum difference less than or greater than the moveDurr that either of the Base's can vary
    *    canGoOff = bool array dictating weather the a paddy will go off
    * 
    * Algorithm:
    *      streak <- PlayerPrefs.get(streak)
    *      X <- 1 + Floor(steak / thresh)
    *              // if streak < thresh: X = 1, if thresh < streak < 2*thresh: = X = 2 
    *      Y <- (streak/thresh) mod 1
    *              // if streak = X*thresh + b: Y = b
    *          // All variables are integers
    *      goingOffIndexes[] <- Rand.NumberOfRange(0,5,X) // size = X
    *              // Randomly select the X paddy indexes from [0,5]
    *      for each index i of goingOffIndexes[]:
    *              canGoOff[i] <- true
    *      for each paddy WITH a corresponding index in goingOffIndexes[]: // X paddies
    *              r <- Random.Range(-diff, diff)
    *              paddy.speed <- CBase + Y*s + r
    *      for each paddy WITHOUT a corresponding index in goingOffIndexes[]: // 6-X paddies
    *              r <- Random.Range(-diff, diff)
    *              paddy.speed <- UBase + Y*s + r
    */
    void initializePaddies()
    {

        // StartUp streak, X, and Y
        // streak = PlayerPrefs.GetInt("Streak");
        X = 1 + (int) Mathf.Floor((float)streak / (float)thresh);
        Y = (int) ((float)streak / (float)thresh) % 1;

        // Determine the X paddies that will go off
        for (int i = 0; i < X; i++)
        {
            int ri = Random.Range(0, 5);
            while (canGoOff[ri] == true) ri = Random.Range(0, 5);
            canGoOff[ri] = true;
        }

        Debug.Log($"canGoOffs: {canGoOff[0]}, {canGoOff[1]}, {canGoOff[2]}, {canGoOff[3]}, {canGoOff[4]}, {canGoOff[5]}");

        // Determine and set the cook Speed and initial cook Level for each paddy
        float r, speed, level;
        for (int i = 0; i < 6; i++)
        {
            r = Random.Range(-diff, diff);

            if (canGoOff[i])
            {
                speed = CBase + r + (Y * s);
                level = CInitial;
            }
            else
            {
                speed = UBase + r;
                level = UInitial;
            }

            paddies[i].GetComponent<Paddy>().cookSpeed = speed;
            paddies[i].GetComponent<Paddy>().cookLevel = level;

            Debug.Log($"Paddy #{i}: speed = {speed}, level = {level}, r = {r}");
        }
    }


    // PLATING FUNCTIONS
    //public void PutPaddyDown(int paddyID)
    //{
    //    paddies[paddyID].GetComponent<Paddy>().endPlating();
    //}

}
