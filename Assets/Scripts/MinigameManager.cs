using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MinigameManager : MonoBehaviour
{
    [SerializeField] int minigameIndex = 0;
    [SerializeField] int numOfMinigames = 8;

    [SerializeField] Animator borderAnim;

    public enum TimerStructure
    {
        SurviveTimer, // survive until the showTimer ends
        CompleteBeforeTimer, // complete task before showTimer ends
        NoTimer // minigame is won or lost based off minigame's logic
    }
    public TimerStructure timerStructure;

    public enum MinigameStatus
    {
        playing,
        minigamePaused,
        timerPaused,
        won,
        lost
    }
    public MinigameStatus status;

    int gameMode;

    float maxPossibleTime = 16f;
    public float timeToComplete = 5f;
    float timerF;
    float transDurr = -1; // time it takes to transition to next scene; -1 means transition should be instant
    bool lost = false, won = false, paused = false;
    int timerI;
    int difficulty;

    [SerializeField] Sprite[] leviSprites;

    [SerializeField] GameObject border, backdropMasking, backdropMasked, leviTimer;

    //public TextMeshProUGUI timerTMP, resultTMP;
    //public GameObject resultTextObj, resultsBackdropObj, timerBackdropObj;

    EndlessRun endlessRun;
    StoryLevelRun storyRun;
    MinigameColorScheme currColorScheme, nextColorScheme;

    /** TO CREATE AND WRITE A NEW ENDLESS RUN TO JSON */
    //endlessRun = new EndlessRun(4,0);
    //string json = JsonUtility.ToJson(endlessRun);
    //Debug.Log(json);
    //File.WriteAllText(Application.dataPath + "/Assets/Scripts/JSON/endlessRun.json", json);

    private void Start()
    {
        gameMode = PlayerPrefs.GetInt("GameMode");
        gameMode = 0; // !!! TESTING: DONT KEEP THIS !!!
        if (gameMode == 0) //endless
        {
            string json = File.ReadAllText(Application.dataPath + "/Assets/Scripts/JSON/endlessRun.json");
            endlessRun = JsonUtility.FromJson<EndlessRun>(json);
            difficulty = endlessRun.difficulty;

            json = File.ReadAllText(Application.dataPath + "/Assets/Scripts/JSON/colorSchemes.json");
            AllColorSchemes allSchemes = JsonUtility.FromJson<AllColorSchemes>(json);
            int i = endlessRun.minigameOrder[endlessRun.index+1]; // the index of the minigame to be played next
            nextColorScheme = allSchemes.getColorScheme(i);

            //nextColorScheme = 




        }
        else if (gameMode >= 1 && gameMode <= 3) // story level
        {
            string jsonFile = File.ReadAllText(Application.dataPath + "/Assets/Scripts/JSON/level" + gameMode + ".json");
            storyRun = JsonUtility.FromJson<StoryLevelRun>(jsonFile);
        }

        if (timeToComplete > maxPossibleTime)
            timeToComplete = maxPossibleTime;

        border.SetActive(true);
        
        backdropMasking.SetActive(true);
        backdropMasked.SetActive(true);

        if (timerStructure == TimerStructure.NoTimer) // minigame has no showTimer
        {
            leviTimer.SetActive(false);
        }
        else // minigame has a showTimer
        {
            timerF = timeToComplete;
            timerI = (int) timerF;
            setLeviTimerSprite(timerI);
        }
    }

    public void setMinigameDuration(int dur)
    {
        if (timerStructure == TimerStructure.NoTimer) return;

        timerI = dur;
        timerF = dur;
    }


    private void FixedUpdate()
    {
        if (paused) return;

        if (timerStructure != TimerStructure.NoTimer && status == MinigameStatus.playing) // has a showTimer, and game isn't over
        {
            if (timerF >= 0) // minigame is still being played
            {
                if (Mathf.CeilToInt(timerF) != timerI)
                {
                    timerI = Mathf.CeilToInt(timerF);
                    setLeviTimerSprite(timerI);
                }

                timerF -= Time.fixedDeltaTime;
            }
            else // 
            {
                timerF = 0;
                timerI = 0;
                setLeviTimerSprite(timerI);
                
                if (timerStructure == TimerStructure.CompleteBeforeTimer)
                    LoseCondition();
                else if (timerStructure == TimerStructure.SurviveTimer)
                    WinCondition();
            }

        }

    }

    public void WinCondition()
    {
        if (status == MinigameStatus.won || status == MinigameStatus.lost) return; // Win/Lose Condition was already called.
        else if (status == MinigameStatus.minigamePaused)
        {
            Debug.LogError("ERROR: Minigame was won/lost while paused (shouldn't be possible)");
            return;
        }

        status = MinigameStatus.won;

        int s = PlayerPrefs.GetInt("Streak");
        PlayerPrefs.SetInt("Streak", s + 1); // increase the current streak by one

        Debug.Log("LOSE");

        int next = 1; // SHOULD INSTEAD BE THE NEXT MINIGAME
        StartCoroutine(WaitToLoad(next)); // wait to load scene 1 (in between scene)
    }

    public void WinCondition(float _transDurr)
    {
        if (status == MinigameStatus.won || status == MinigameStatus.lost) return; // Win/Lose Condition was already called.
        else if (status == MinigameStatus.minigamePaused)
        {
            Debug.LogError("ERROR: Minigame was won/lost while paused (shouldn't be possible)");
            return;
        }

        if (_transDurr < 0) transDurr = 0;
        else transDurr = _transDurr;

        status = MinigameStatus.won;

        int s = PlayerPrefs.GetInt("Streak");
        PlayerPrefs.SetInt("Streak", s + 1); // increase the current streak by one

        Debug.Log("LOSE");

        int next = 1; // SHOULD INSTEAD BE THE NEXT MINIGAME
        StartCoroutine(WaitToLoad(next)); // wait to load scene 1 (in between scene)
    }

    public void LoseCondition()
    {
        if (status == MinigameStatus.won || status == MinigameStatus.lost) return; // Win/Lose Condition was already called.
        else if (status == MinigameStatus.minigamePaused)
        {
            Debug.LogError("ERROR: Minigame was won/lost while paused (shouldn't be possible)");
            return;
        }

        status = MinigameStatus.lost;

        int l = PlayerPrefs.GetInt("Lives");
        PlayerPrefs.SetInt("Lives", l - 1); // decrease lives by one
        
        Debug.Log("LOSE");

        int next = 1; // SHOULD INSTEAD BE THE NEXT MINIGAME
        StartCoroutine(WaitToLoad(next)); // wait to load scene 1 (in between scene)
    }

    public void LoseCondition(float _transDurr)
    {
        if (status == MinigameStatus.won || status == MinigameStatus.lost) return; // Win/Lose Condition was already called.
        else if (status == MinigameStatus.minigamePaused)
        {
            Debug.LogError("ERROR: Minigame was won/lost while paused (shouldn't be possible)");
            return;
        }

        if (_transDurr < 0) transDurr = 0;
        else transDurr = _transDurr;

        status = MinigameStatus.lost;
        
        int l = PlayerPrefs.GetInt("Lives");
        PlayerPrefs.SetInt("Lives", l - 1); // decrease lives by one
        
        Debug.Log("LOSE");

        int next = 1; // SHOULD INSTEAD BE THE NEXT MINIGAME
        StartCoroutine(WaitToLoad(next)); // wait to load scene 1 (in between scene)
    }


    IEnumerator WaitToLoad(int scene)
    {
        if (transDurr < 0) transDurr = 1;

        yield return new WaitForSeconds(transDurr); // wait 1 sec
        SceneManager.LoadScene(scene); // load scene
    }

    public void PauseTimer(bool isPaused)
    {
        if (isPaused) status = MinigameStatus.timerPaused;
        else status = MinigameStatus.playing;
    }

    public void PauseMinigame(bool isPaused)
    {
        if (isPaused)
        {
            Time.timeScale = 0f;
            status = MinigameStatus.minigamePaused;
        }
        else
        {
            Time.timeScale = 1f;
            status = MinigameStatus.playing;
        }
    }

    private void setLeviTimerSprite(int spriteIndex)
    {
        leviTimer.GetComponent<Image>().sprite = leviSprites[spriteIndex];
    }

}