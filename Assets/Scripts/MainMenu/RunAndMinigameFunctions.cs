using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class MinigameData
{
    public int minigame;
    public int difficulty;
    public MinigameColorScheme colorScheme;

    public MinigameData(int _minigame, int _difficulty, MinigameColorScheme _colorScheme)
    {
        minigame = _minigame;
        difficulty = _difficulty;
        colorScheme = _colorScheme;
    }
}

public class EndlessRun
{
    public int[] minigameOrder = new int[24];
    public int index;
    public int difficulty;
    public int lives;
    public int streak;

    public EndlessRun(int _orderIndex, int _lives, int _streak, int _difficulty)
    {
        index = _orderIndex;
        difficulty = _difficulty;
        lives = _lives;
        streak = _streak;
    }

    // Called by InBetween
    public void RandomizeMinigameOrder(int numOfMinigames)
    {
        List<int> entries = new List<int>();

        for (int i = 0; i < numOfMinigames; i++)
        {
            int r = Random.Range(1, numOfMinigames);
            bool keepGoing = true;

            while (keepGoing)
            {
                if (entries.Contains(r))
                    if (r == numOfMinigames) r = 1;
                    else r++;
                else
                    keepGoing = false;
            }

            minigameOrder[i] = r;
            entries.Add(r);
        }

        minigameOrder[numOfMinigames] = 0; // in-between scene
    }
}

public class StoryLevelRun
{
    List<int[]> minigameOrder;
    int currI;
    int levelNum;

    //
    public StoryLevelRun(int level)
    {
        levelNum = level;
    }
}
public class MinigameColorScheme
{
    public Vector3 backgroundColor;
    public Vector3 borderColor;
    public Vector3 leviColor;

    public MinigameColorScheme(Vector3 background, Vector3 border, Vector3 levi)
    {
        backgroundColor = background;
        borderColor = border;
        leviColor = levi;
    }

    //MinigameData getCurrMinigameData()
    //{

    //    return null;
    //}

    //MinigameData getNextMinigameData()
    //{
    //    int next;
    //    int diff;
    //    MinigameColorScheme nextColorScheme;

    //    if (gameMode == 0)
    //    {
    //        next = endlessRun.minigameOrder[endlessRun.indexInMGOrder + 1];
    //        diff = endlessRun.difficulty;
    //        nextColorScheme = getColorScheme(next);
    //    }
    //    else
    //    {

    //    }

    //    return null;
    //}
}

public class AllColorSchemes
{
    public List<MinigameColorScheme> colorSchemes;

    public AllColorSchemes()
    {
        Vector3 white = new Vector3(255, 255, 255);

        for (int i = 0; i <= 24; i++) // initialize all the color schemes as just all white
            colorSchemes.Add(new MinigameColorScheme(white, white, white));
    }

    public AllColorSchemes(bool initialize)
    {

    }

    public MinigameColorScheme getColorScheme(int index)
    {
        string jsonFile = File.ReadAllText(Application.dataPath + "/Assets/Scripts/JSON/colorSchemes.json");
        AllColorSchemes allSchemes = JsonUtility.FromJson<AllColorSchemes>(jsonFile);
        return allSchemes.colorSchemes[index];
    }
}



