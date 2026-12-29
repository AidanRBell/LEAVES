using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MinigameManager : MonoBehaviour
{
    bool inMinigame = false;

    [SerializeField] GameObject[] borderPeices;
    [SerializeField] GameObject backdropMasking, backdropMasked, levi;
    [SerializeField] Sprite[] leviSprites;
    bool transitioning = false;

    [SerializeField] MiddleMan middleMan; // script in the minigame that speaks with MinigameManager
    public static int mGOffset;
    [SerializeField] static int minigameCount = 25;
    [SerializeField] float maxPossibleTime = 16;
    [SerializeField] float transitionTime;
    float elapsedTime = 0;

    GameData data;
    MinigameSpecifics specifics, nextSpecifics;
    Minigame curr, next;

    TimerStructure timerStruct;

    float timerF; // actual timer
    int timerI; // timer rounded up

    // VARIABLES FOR JUST DEVELOPING MINIGAMES OUTSIDE OF THE GAMEPLAY LOOP
    public bool DEVELOPING_MINIGAME = false;
    public TimerStructure devTimerStruct = TimerStructure.NoTimer;
    public float devTimerDurr = 10f;
    public int devDifficulty;

    enum GameState
    {
        preparing,
        playing,
        gamePaused, // when the player pauses the game, also pauses the timer
        timerPaused, // when a specific minigame pauses the timer (just Cat Feeding as far as I know)
        won,
        lost,
    } GameState state;

    private void Start()
    {
        if (middleMan == null)
            Debug.LogError("ERROR: No middle man is assigned to Minigame Manager!");
        else
        {
            if (DEVELOPING_MINIGAME)
                DEV_SETUP_MINIGAME();
            else
                SetUpMinigame();
        }
    }

    private void Update()
    {
        if (inMinigame)
        {
            if (state == GameState.playing && timerStruct != TimerStructure.NoTimer)
            {
                if (timerF >= 0) // minigame is still being played
                {
                    if (Mathf.CeilToInt(timerF) != timerI)
                    {
                        timerI = Mathf.CeilToInt(timerF);
                        setLeviTimerSprite(timerI);
                    }

                    timerF -= Time.deltaTime;
                }
                else // timer has ran out
                {
                    timerF = 0;
                    timerI = 0;
                    setLeviTimerSprite(timerI);

                    // WE MIGHT NEED A WAY TO HAVE CUSTOM TRANSITION TIMES PER MINIGAME
                    if (timerStruct == TimerStructure.CompleteBeforeTimer)
                        LoseCondition(1f);
                    else
                        WinCondition(1f);
                }
            }

            if (state == GameState.won || state == GameState.lost)
            {
                if (transitioning)
                {
                    transitionColorPallette();
                    // close border
                }
            }

        }
    }

    private void SetUpMinigame() // ensure this accounts for LEVEL 4
    {
        state = GameState.preparing;

        string dataJson = File.ReadAllText(Application.dataPath + "/SaveData/gameData.sav");
        string specificsJson = File.ReadAllText(Application.dataPath + "/SaveData/minigameSpecifics.json");

        data = JsonUtility.FromJson<GameData>(dataJson);

        MinigameSpecificsWrapper specWrapper = JsonUtility.FromJson<MinigameSpecificsWrapper>(specificsJson);

        curr = data.order.minigameList[data.indexInMGOrder]; // gets the current minigame details (index and difficulty)

        if (data.indexInMGOrder >= data.order.minigameList.Count-1) // this is the last minigame in the count
        {
            if (data.gameMode == 0) // endless; thus we should reset the minigame order
            {
                if (data.currDifficulty < 5) data.currDifficulty++;
                data.order.RandomizeEndlessOrder(data.currDifficulty); // randomizes a new minigame order with an increased difficulty
                data.indexInMGOrder = 0;
                next = data.order.minigameList[data.indexInMGOrder];
            }
            else // level; thus the run should end after this
            {
                data.indexInMGOrder++;
                next = null;
            }
        }
        else // this is not the last minigame in the list
        {
            data.indexInMGOrder++;
            next = data.order.minigameList[data.indexInMGOrder];
        }

        middleMan.setDifficulty(curr.difficulty);

        specifics = specWrapper.specifics[curr.index]; // gets the specifics of the current minigame

        setColorPallette(specifics.primaryColor, specifics.secondaryColor);
        flashLogo(specifics.logoFileName); // NOT PROPERLY IMPLEMENTED YET
        playSong(specifics.songFileName);
        
        if (next != null) // if there is a next minigame: set up it's specifics
            nextSpecifics = specWrapper.specifics[next.index];

        timerStruct = specifics.timerStructure;
        if (timerStruct == TimerStructure.NoTimer)
            levi.SetActive(false);
        else
        {
            setMinigameTimer(specifics.timersByDifficulty[curr.difficulty]);
            setLeviTimerSprite(timerI);
            levi.SetActive(true);
        }

        backdropMasked.SetActive(true);
        backdropMasking.SetActive(true);
        foreach (GameObject border in borderPeices)
            border.SetActive(true);

        state = GameState.playing;
        inMinigame = true;
    }

    void DEV_SETUP_MINIGAME()
    {
        state = GameState.preparing;

        if (middleMan == null)
            Debug.Log("REMINDER: middle man is not assigned to minigame manager");
        else
            middleMan.setDifficulty(devDifficulty);

        timerStruct = devTimerStruct;
        if (timerStruct == TimerStructure.NoTimer)
            levi.SetActive(false);
        else
        {
            setMinigameTimer(devTimerDurr);
            setLeviTimerSprite(timerI);
            levi.SetActive(true);
        }

        backdropMasked.SetActive(true);
        backdropMasking.SetActive(true);
        foreach (GameObject border in borderPeices)
            border.SetActive(true);

        state = GameState.playing;
        inMinigame = true;
    }

    public void WinCondition(float transDurr)
    {
        if (state == GameState.won || state == GameState.lost) return; // Win/Lose Condition has already been called
        else if (state == GameState.gamePaused)
        {
            Debug.LogError("ERROR: Minigame was won/lost while paused (shouldn't be possible)");
            return;
        }

        Debug.Log("Win Condition :)");
        if (middleMan != null) middleMan.GameConcluded(true);

        if (DEVELOPING_MINIGAME)
            return;

        state = GameState.won;
        // play sound effect

        data.streak++;

        if (next == null)
            CompletedLevel();
        else
            StartCoroutine(WaitToTransition(transDurr));
    }

    public void LoseCondition(float transDurr)
    {
        if (state == GameState.won || state == GameState.lost) return; // Win/Lose Condition has already been called
        else if (state == GameState.gamePaused)
        {
            Debug.LogError("ERROR: Minigame was won/lost while paused (shouldn't be possible)");
            return;
        }

        Debug.Log("Lose Condition :(");
        if (middleMan != null) middleMan.GameConcluded(false);

        if (DEVELOPING_MINIGAME)
            return;

        state = GameState.lost;
        // play sound effect

        data.lives--;

        if (data.lives <= 0)
            GameOver();
        else if (data.gameMode >= 1 && data.gameMode <= 3)
        {
            data.order.minigameList.Add(curr); // if it's level 1 to 3, then queue this current minigame to the end
            if (next == null) next = curr; // if this was the last minigame, then the player will have to replay this minigame
        }

        if (next == null)
        {
            CompletedLevel();
        }
        else
        {
            if (transDurr < 1) transDurr = 1;
            StartCoroutine(WaitToTransition(transDurr));
        }
    }

    public void WinCondition()
    {
        WinCondition(1f);
    }

    public void LoseCondition()
    {
        LoseCondition(1f);
    }

    void GameOver()
    {
        Debug.Log("GAME OVER (lost all lives)");
    }

    void CompletedLevel()
    {
        Debug.Log($"Completed Level {data.gameMode}!");
    }

    void TransitionToNextMinigame()
    {
        transitioning = true;
        StartCoroutine(WaitToConclude(1.5f, next.index + mGOffset));
    }

    public void PauseTimer(bool isPaused)
    {
        if (isPaused)
            state = GameState.timerPaused;
        else
            state = GameState.playing;
    }

    public void PauseMinigame(bool isPaused)
    {
        if (isPaused)
        {
            Time.timeScale = 0f;
            state = GameState.gamePaused;
        }
        else
        {
            Time.timeScale = 1f;
            state = GameState.playing;
        }
    }

    void setColorPallette(Color primary, Color secondary)
    {
        backdropMasked.GetComponent<Image>().color = secondary;

        foreach (GameObject border in borderPeices)
            border.GetComponent<Image>().color = primary;
        levi.GetComponent<Image>().color = primary;
    }

    void transitionColorPallette()
    {
        elapsedTime += Time.deltaTime;
        float transitionSpeed = Mathf.Clamp01(elapsedTime / transitionTime);

        Color newPrimary =
            Color.Lerp(levi.GetComponent<Image>().color, nextSpecifics.primaryColor, transitionSpeed);
        levi.GetComponent<Image>().color = newPrimary;
        foreach (GameObject border in borderPeices)
            border.GetComponent<Image>().color = newPrimary;

        backdropMasked.GetComponent<Image>().color =
            Color.Lerp(backdropMasked.GetComponent<Image>().color, nextSpecifics.secondaryColor, transitionSpeed);
    }

    void setMinigameTimer(float t)
    {
        if (Mathf.CeilToInt(t) > maxPossibleTime)
            t = maxPossibleTime;

        timerI = Mathf.CeilToInt(t);
        timerF = timerI;
    }


    void setLeviTimerSprite(int time)
    {
        if (time < 0 || time > maxPossibleTime)
        {
            Debug.LogError($"Set sprite timer out of range [0,{maxPossibleTime}]: {time}");
            return;
        }
        if (leviSprites.Length < maxPossibleTime)
        {
            Debug.LogError("leviSprites.Length < maxPossibleTime");
            if (time > leviSprites.Length)
                time = leviSprites.Length;
            return;
        }

        levi.GetComponent<Image>().sprite = leviSprites[time];
    }

    // NOT PROPERLY IMPLEMENTED YET
    void flashLogo(string logoFileName) 
    {

    }

    // NOT PROPERLY IMPLEMENTED YET
    void playSong(string songFileName)
    {

    }

    IEnumerator WaitToConclude(float waitTime, int nextScene)
    {
        if (waitTime < 0) waitTime = 1;
        yield return new WaitForSeconds(waitTime);

        SceneManager.LoadScene(nextScene);
    }

    IEnumerator WaitToTransition(float waitTime)
    {
        if (waitTime < 0) waitTime = 1;
        yield return new WaitForSeconds(waitTime);

        TransitionToNextMinigame();
    }

    MinigameSpecificsWrapper LoadSpecificsWrapperFromJson()
    {
        string filePath = Application.dataPath + "/SaveData/minigameSpecifics.sav";
        string json = File.ReadAllText(filePath);
        return JsonUtility.FromJson<MinigameSpecificsWrapper>(json);
    }
}

[Serializable]
public class GameData
{
    public int gameMode;
    public int indexInMGOrder;
    public int currDifficulty;
    public int streak;
    public int lives;
    public MinigameOrder order;

    public GameData(int mode)
    {
        if (mode < 0 || mode > 4)
        {
            Debug.LogError($"Game Mode isn't in range [0,4]: {mode}");
            mode = 0; // sets it to endless
        }

        gameMode = mode;
        indexInMGOrder = 0;
        currDifficulty = 0;
        streak = 0;

        if (gameMode == 4) // only level 4 has one life
            lives = 1;
        else
            lives = 4;

        LoadOrder();
    }

    public void SaveData()
    {
        string fileName = Application.dataPath + "/SaveData/gameData.sav";
        string json = JsonUtility.ToJson(this, true);
        File.WriteAllText(fileName, json);
    }

    public void LoadOrder()
    {
        order = new MinigameOrder();

        if (gameMode == 0)
            order.RandomizeEndlessOrder(streak/25);
        else if (gameMode >= 1 && gameMode <= 3)
            order = LoadLevelOrder(gameMode);
        else
            order.AddMinigame(25, 1);
    }

    MinigameOrder LoadLevelOrder(int level)
    {
        if (level > 3 || level < 1) return null;

        string fileName = Application.dataPath + $"/SaveData/level{level}.sav";
        string json = File.ReadAllText(fileName);
        return JsonUtility.FromJson<MinigameOrder>(json);
    }
    public void EraseGameDataJson() // sets the game data json to one indicating it's not in a current game
    {
        gameMode = -1;
        streak = -1;
        lives = -1;
        indexInMGOrder = -1;
        currDifficulty = -1;
        order = new MinigameOrder();

        SaveData();
    }
}

[Serializable]
public class MinigameOrder
{
    public List<Minigame> minigameList;

    public MinigameOrder()
    {
        minigameList = new List<Minigame>();
    }

    public void RandomizeEndlessOrder(int diff)
    {
        List<Minigame> rOrder = new List<Minigame>(); // INCOMPLETE
    }

    public void AddMinigame(int index, int diff)
    {
        minigameList.Add(new Minigame(index, diff));
    }
}

[Serializable]
public class Minigame
{
    public int index;
    public int difficulty;

    public Minigame(int index, int diff)
    {
        if (diff < 0 || diff > 5)
        {
            Debug.LogError("initialized minigame difficulty isn't within [0,5]: " + diff);
            difficulty = 0;
        }
        else
            difficulty = diff;

        if (index < 0 || index > 24)
        {
            Debug.LogError("initialized minigame index isn't within [0,24]: " + index);
            this.index = 1;
        }
        else
            this.index = index;
    }
}

[Serializable]
public class MinigameSpecificsWrapper
{
    public MinigameSpecifics[] specifics;

    public MinigameSpecificsWrapper()
    {
        specifics = new MinigameSpecifics[25];
    }

    public void SetSpecifics(MinigameSpecifics s)
    {
        specifics[s.index] = s;
    }

    public void SaveToJson()
    {
        string filePath = Application.dataPath + "/SaveData/minigameSpecifics.sav";

        string wrapperJson = JsonUtility.ToJson(this, true);
        //Debug.Log(wrapperJson);

        File.WriteAllText(filePath, wrapperJson);
    }
}

[Serializable]
public class MinigameSpecifics
{
    public int index;
    public string tagLine;
    public string logoFileName;
    public string songFileName;
    public Color primaryColor;
    public Color secondaryColor;
    public TimerStructure timerStructure;
    public float[] timersByDifficulty;


    public MinigameSpecifics
        (int index, string tagline, string logoFileName, string songFileName,
         Color primary, Color secondary, TimerStructure timerStruct, float diff0Durr,
         float diff1Durr, float diff2Durr, float diff3Durr, float diff4Durr, float diff5Durr)
    {
        if (index < 0 || index > 24)
        {
            Debug.LogError("ERROR: inputted minigame specifics' index is out of range [0,24]: " + index);
            return;
        }

        this.index = index;
        this.tagLine = tagline;
        this.logoFileName = logoFileName;
        this.songFileName = songFileName;
        this.primaryColor = primary;
        this.secondaryColor = secondary;
        this.timerStructure = timerStruct;

        timersByDifficulty = new float[6] { diff0Durr, diff1Durr, diff2Durr, diff3Durr, diff4Durr, diff5Durr };
    }

    public override string ToString()
    {
        string t = "Undefined";
        if (timerStructure == TimerStructure.NoTimer) t = "None";
        else if (timerStructure == TimerStructure.CompleteBeforeTimer) t = "Complete Before Timer Ends";
        else if (timerStructure == TimerStructure.SurviveTimer) t = "Survive Until Timer Ends";

        string s = $"Minigame [{index}]: {tagLine}.\n"
            + $"Primary: {primaryColor.ToString()}, Secondary: {secondaryColor.ToString()}\n"
            + $"Timer Strcture: {t}\n"
            + $"Timers by Difficulty:";

        for (int i = 0; i < timersByDifficulty.Length; i++)
            s += $" ({i},{timersByDifficulty[i]}),";

        return s;
    }
}

public enum TimerStructure
{
    SurviveTimer,
    CompleteBeforeTimer,
    NoTimer
}
