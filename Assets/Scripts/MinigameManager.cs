using JetBrains.Annotations;
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MinigameManager : MonoBehaviour
{
    [SerializeField] MiddleMan middleMan; // script in the minigame that speaks with MinigameManager
    [SerializeField] static int mGOffset;
    [SerializeField] static int minigameCount = 25;
    public GameData data;
    public MinigameSpecifics specifics;

    private void Start()
    {
        if (middleMan != null && middleMan.isMinigame)
            SetUpMinigame();
    }

    public void NewGame(int gameMode)
    {
        data = new GameData(gameMode);
        data.SaveData();
        SceneManager.LoadScene(data.order.minigameList[0].id + mGOffset);
    }

    private void SetUpMinigame() // ensure this accounts for LEVEL 4
    {
        string dataJson = File.ReadAllText("gameData.json");
        string specificsJson = File.ReadAllText("gameData.json");

        data = JsonUtility.FromJson<GameData>(dataJson);

        MinigameSpecificsWrapper specWrapper = JsonUtility.FromJson<MinigameSpecificsWrapper>(specificsJson);

        int x = data.streak % minigameCount;
        Minigame m = data.order.minigameList[x]; // this gives us the current minigame's ID and difficulty

        specifics = specWrapper.minigames[m.id]; // gets the specifics of the current minigame

        // get color pallette
        // set minigame difficulty
        // get timer structure
        // get timer if timerStructure != noTimer
    }

    // called at the start of each minigame
    public void LoadData()
    {
        string json = File.ReadAllText("gameData.json");
        data = JsonUtility.FromJson<GameData>(json);
    }

    public void WinCondition(float waitTimer)
    {

    }

    public void LoseCondition(float waitTimer)
    {

    }

    public void WinCondition()
    {
        WinCondition(1f);
    }

    public void LoseCondition()
    {
        LoseCondition(1f);
    }

    public void SetUpColorPallette(int minigameIndex)
    {

    }
}

[Serializable]
public class GameData
{
    public int gameMode;
    public int streak;
    public int lives;
    public MinigameOrder order;

    public GameData(int mode)
    {
        gameMode = mode;
        streak = 0;
        lives = 4;
        order = new MinigameOrder();
        LoadOrder();
    }

    public void SaveData()
    {
        string json = JsonUtility.ToJson(this);
        File.WriteAllText("gameData.json", json);
    }

    public void LoadOrder()
    {
        if (gameMode < 0 || gameMode > 4)
        {
            Debug.LogError($"Game Mode isn't in range [0,4]: {this.gameMode}");
            gameMode = 0;
        }

        order = new MinigameOrder();

        if (gameMode == 0)
            order.RandomizeEndlessOrder(streak/25);
        else if (gameMode >= 1 && gameMode <= 3)
            order = JsonUtility.FromJson<MinigameOrder>("level" + this.gameMode.ToString() + ".json");
        else
            order.AddMinigame(25, 1);
            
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
    public int id;
    public int difficulty;

    public Minigame(int index, int diff)
    {
        if (diff < 1 || diff > 5)
        {
            Debug.LogError("initialized minigame difficulty isn't within [1,5]: " + diff);
            difficulty = 1;
        }
        else
            difficulty = diff;

        if (index < 1 || index < 25)
        {
            Debug.LogError("initialized minigame index isn't within [1,25]: " + index);
            id = 1;
        }
        else
            id = index;
    }
}


public class MinigameSpecificsWrapper
{
    public List<MinigameSpecifics> minigames;

    public void MinigameSpecifics()
    {
        minigames = new List<MinigameSpecifics>();
    }
}

public class MinigameSpecifics
{
    int index;
    string tagLine;
    string logoFileName;
    string songFileName;
    Color primaryColor;
    Color secondaryColor;
    int timerStructure; // 0 = none, 1 = completeBefore, 2 = surviveUntil
    float[] timersByDifficulty;

    public MinigameSpecifics
        (int index, string tagline, string logoFileName, string songFileName,
         Color primary, Color secondary, int timerStruct, float[] timersByDifficulty)
    {
        this.index = index;
        this.tagLine = tagline;
        this.logoFileName = logoFileName;
        this.songFileName = songFileName;
        this.primaryColor = primary;
        this.secondaryColor = secondary;
        this.timerStructure = timerStruct;
        this.timersByDifficulty = timersByDifficulty;
    }
} 