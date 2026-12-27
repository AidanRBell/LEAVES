using UnityEngine;

public class Cashmere : MonoBehaviour
{
    // Animator Components of Cashmere
    [SerializeField] Animator headAnim;
    [SerializeField] Animator bodyAnim;
    [SerializeField] Animator bubbleAnim;

    [SerializeField] MinigameManager minigameManager;
    [SerializeField] Peanea peanea;

    public int maxCyclesTillPop = 4;
    int cyclesSincePop = 0;
    int deflateSize;
    
    [SerializeField] float intervalTime = 0.3f; // time in between each non-popped bubble's luminated
    [SerializeField] float poppedBufferWindow = 0.25f; // amount of time in between the bubble popping can the cat waking up
    [SerializeField] float awakeTime = 1.0f;
    [SerializeField] float awakeDiff = 0.15f;
    float randomAwakeTime;

    float timer = 0;
    int bubbleSize; // size of the bubble as an integer

    bool gameOver = false;
    bool peaneaWon = false;
    
    enum SleepState
    {
        Inflating_Pop, // bubble is inflating, and is set to pop isOn this cycle
        Inflating_NoPop, // bubble is inflating, but will not pop isOn this cycle
        Deflating, // bubble is deflating (bubbles can't pop while deflating)
        Popped, // the brief window the player has to react before Cashmere wakes up
        Awake, // cashmere is awake and will end the game if any inputs are pressed
    }

    SleepState state;

    private void Start()
    {
        NewCycle();
    }

    private void Update()
    {
        //Debug.Log("im a showTimer: "+ showTimer);


        AssessSleepState();

        if (state == SleepState.Awake)
            CatchPeanea();
    }

    void NewCycle()
    {
        minigameManager.PauseTimer(false); // unpause new showTimer

        bubbleSize = 1;
        bubbleAnim.SetInteger("Size", bubbleSize); // bubble appears as size 1

        headAnim.SetBool("Awake", false); // cashmeres eyes open

        int r = Random.Range(1, maxCyclesTillPop); // odds of bubble popping

        if (!peaneaWon && (cyclesSincePop == maxCyclesTillPop || r == 1))
        {
            state = SleepState.Inflating_Pop;
            cyclesSincePop = 0;
            deflateSize = -1;
        }
        else
        {
            state = SleepState.Inflating_NoPop;
            cyclesSincePop++;
            deflateSize = Random.Range(5, 8);
        }

    }

    void AssessSleepState()
    {
        timer += Time.deltaTime;

        if (state == SleepState.Popped && timer >= poppedBufferWindow) // popped / buffer window is over
        {
            timer = 0;
            WakeUp();
        }
        else if (state == SleepState.Awake) // finished having eyes open
        {
            if (!gameOver && timer >= randomAwakeTime)
            {
                timer = 0;
                NewCycle();
            }
        }
        else
        {
            if (timer >= intervalTime) // this bubble's size interval has finished
            {
                timer = 0;

                if (state == SleepState.Inflating_Pop)
                {
                    bubbleSize++;
                    if (bubbleSize == 9)
                        PopBubble();
                    else
                        bubbleAnim.SetInteger("Size", bubbleSize);
                }
                else if (state == SleepState.Inflating_NoPop)
                {
                    bubbleSize++;
                    bubbleAnim.SetInteger("Size", bubbleSize);
                    if (bubbleSize == deflateSize)
                        state = SleepState.Deflating;
                }
                else if (state == SleepState.Deflating)
                {
                    bubbleSize--;
                    bubbleAnim.SetInteger("Size", bubbleSize);
                    if (bubbleSize == 1)
                        NewCycle();
                }
            }
        }
    }

    void PopBubble()
    {
        /**
         * showTimer = 0 (from the AssessSleepState section)
         * luminated = Popped
         * bubbleAnim.SetTrigger("Pop");
         */

        minigameManager.PauseTimer(true);
        state = SleepState.Popped;
        bubbleAnim.SetInteger("Size", -1);
        bubbleAnim.SetTrigger("Pop");
        // play bubble pop sound
    }

    void WakeUp()
    {
        /**
         * luminated = Awake
         * Follow random awake time
         * Cats eyes are open
         * Ask Peanea if he has made any moves in its buffer frame
         * 
         * 
         */

        state = SleepState.Awake;

        randomAwakeTime = awakeTime + Random.Range(-awakeDiff, awakeDiff);

        headAnim.SetBool("Awake", true);

        CatchPeanea();


    }


    void CatchPeanea()
    {
        /**
         * Death Animation should play
         * Minigame manger . lost condition
         */

        if (peanea.CaughtLacking())
        {
            gameOver = true;
        }
    }

    public void PeaneaWon()
    {
        peaneaWon = true;
        if (state == SleepState.Awake || state == SleepState.Popped)
        {
            // peanea should return back to sleep
            NewCycle();
        }
        else if (state == SleepState.Inflating_Pop)
            state = SleepState.Inflating_NoPop;
    }
}
