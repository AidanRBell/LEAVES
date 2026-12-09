using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.IO;
using System.Xml.Serialization;

public class InBetween : MonoBehaviour
{
    // SLOGANS

    public string[] minigameSlogans;
    /**
     *  = {
        "EAT THE FLIES",
        "DO THE DISHES",
        "FILE TAXES",
        "SORT LAUNDRY",
        "WALK THE DOG",
        "COOK THE MEAT"
        };
     */
    
    public Color backgroundColor;

    [SerializeField] int numOfMinigames = 24;
    
    bool scheming; // for are we shifting color schemes actively

    EndlessRun endless;
    MinigameData next;

    private void Start()
    {
        if (PlayerPrefs.GetInt("GameMode") == 0) // Endless Run
            ResetEndlessRun();
        else
        {

        }

        


        //currColorScheme = getColorScheme(minigameIndex);
    }

    void FixedUpdate()
    {
        if (scheming)
        {

        }
    }


    void ResetEndlessRun()
    {
        string jsonFile = File.ReadAllText(Application.dataPath + "/Assets/Scripts/JSON/endlessRun.json");

        endless = JsonUtility.FromJson<EndlessRun>(jsonFile);
        endless.difficulty++;

        endless.index = 0;
        endless.RandomizeMinigameOrder(numOfMinigames);
        int nextIndex = endless.minigameOrder[0];

        /** Save Endless Run to it's JSON File */
        string json = JsonUtility.ToJson(endless);
        Debug.Log(json);
        File.WriteAllText(Application.dataPath + "/Assets/Scripts/JSON/endlessRun.json", json);
    }

    void TransitionColorScheme(int index, MinigameColorScheme newScheme)
    {
        AllColorSchemes allSchemes = new AllColorSchemes(true);
        allSchemes.getColorScheme(endless.minigameOrder[0]);

        next = new MinigameData(0, endless.difficulty, allSchemes.getColorScheme(index));

        // ...
    }


    //// Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
    //    if (minigameSlogans.Length != minigameColors.Length)
    //    {
    //        slogan.text = "ERROR: minigameSlogans.Length != minigameColors.Length";
    //        return;
    //    }

    //    livesLeft = PlayerPrefs.GetInt("Lives");
    //    currStreak = PlayerPrefs.GetInt("Streak");

    //    lives.text = "Lives: " + livesLeft;
    //    streak.text = "Streak: " + currStreak;

    //    if (livesLeft <= 0)
    //    {
    //        slogan.text = "GAME OVER";
    //        StartCoroutine(WaitToLoad(0)); // load main menu
    //    }
    //    else
    //    {
    //        // Pick random minigame
    //        int r = Random.Range(0, minigameSlogans.Length);
    //        slogan.text = minigameSlogans[r];
    //        camera.backgroundColor = minigameColors[r];
    //        StartCoroutine(WaitToLoad(r+2)); // +2 because MainMenu = 0, InBetween = 1
    //    }


    //}

    IEnumerator WaitToLoad(int scene)
    {
        yield return new WaitForSeconds(1f); // wait 1 sec
        SceneManager.LoadScene(scene); // load scene
    }

    
}
