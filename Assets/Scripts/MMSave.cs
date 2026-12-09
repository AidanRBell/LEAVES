using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;
using System;
using UnityEngine.UI;

public class MMSave : MonoBehaviour
{
    public enum TimerStructure
    {
        SurviveTimer, // survive until the showTimer ends
        CompleteBeforeTimer, // complete task before showTimer ends
        NoTimer
    }

    public TimerStructure timerStructure;

    //public bool hasTimer = true;

    public float maxTime = 5f;
    private float timerF;
    private float transDurr = -1; // time it takes to transition to next scene
    private bool lost = false, won = false, paused = false;
    private int timerI;
    public TextMeshProUGUI timerTMP, resultTMP;
    public GameObject resultTextObj, resultsBackdropObj, timerBackdropObj;

    private void Start()
    {
        /** LIST COMPONENTS */
        //Component[] comps = resultsBackdropObj.GetComponents<Component>();
        //foreach (Component comp in comps)
        //{
        //    Debug.Log(comp.ToString());
        //}


        resultTextObj.SetActive(false);
        resultsBackdropObj.SetActive(false);

        if (timerStructure == TimerStructure.NoTimer) // minigame has no showTimer
        {
            timerTMP.text = "";
            timerBackdropObj.SetActive(false);
        }
        else // minigame has a showTimer
        {
            timerF = maxTime;
            timerI = (int)timerF;
        }
    }

    public void setMinigameDuration(int dur)
    {
        if (timerStructure == TimerStructure.NoTimer) return;

        timerF = (float)dur;
    }


    private void Update()
    {
        if (paused) return;

        if (!(timerStructure == TimerStructure.NoTimer) && !won && !lost) // has a showTimer, and game isn't over
        {
            if (timerF >= 0 && !paused) // showTimer isn't done
            {
                timerI = (int)Math.Ceiling(timerF);

                if (!timerTMP.text.Equals($"{timerI}"))
                    timerTMP.text = $"{timerI}";

                timerF -= Time.deltaTime;
            }
            else
            {
                if (timerStructure == TimerStructure.CompleteBeforeTimer)
                {
                    timerTMP.text = "0";
                    LoseCondition();
                }
                else if (timerStructure == TimerStructure.SurviveTimer)
                {
                    timerTMP.text = "0";
                    WinCondition();
                }
            }

        }

    }

    public void WinCondition()
    {
        if (won || lost) return; // if WinCondition or LoseCondition was already triggered: return

        won = true;
        int s = PlayerPrefs.GetInt("Streak");
        PlayerPrefs.SetInt("Streak", s + 1); // increase the current streak by one
        Debug.Log("WIN");

        resultTextObj.SetActive(true);
        resultTMP.text = "GOOD JOB";

        resultsBackdropObj.SetActive(true);
        resultsBackdropObj.GetComponent<Image>().color = new Color(82f / 256, 142f / 256, 72f / 256, 1); // make backdrop green

        StartCoroutine(WaitToLoad(1)); // wait to load scene 1 (in between scene)
    }

    public void WinCondition(float durration)
    {
        transDurr = durration;

        if (won || lost) return; // if WinCondition or LoseCondition was already triggered: return

        paused = true;
        won = true;
        int s = PlayerPrefs.GetInt("Streak");
        PlayerPrefs.SetInt("Streak", s + 1); // increase the current streak by one
        Debug.Log("WIN");

        resultTextObj.SetActive(true);
        resultTMP.text = "GOOD JOB";

        resultsBackdropObj.SetActive(true);
        resultsBackdropObj.GetComponent<Image>().color = new Color(82f / 256, 142f / 256, 72f / 256, 1); // make backdrop green

        StartCoroutine(WaitToLoad(1)); // wait to load scene 1 (in between scene)
    }

    public void LoseCondition()
    {
        if (won || lost) return; // if WinCondition or LoseCondition was already triggered: return

        lost = true;
        int l = PlayerPrefs.GetInt("Lives");
        PlayerPrefs.SetInt("Lives", l - 1); // decrease lives by one
        Debug.Log("LOSE");

        resultTextObj.SetActive(true);
        resultTMP.text = "THATS A SHAME";

        resultsBackdropObj.SetActive(true);

        StartCoroutine(WaitToLoad(1)); // wait to load scene 1 (in between scene)
    }

    public void LoseCondition(float durration)
    {
        transDurr = durration;

        if (won || lost) return; // if WinCondition or LoseCondition was already triggered: return

        paused = true;
        lost = true;
        int l = PlayerPrefs.GetInt("Lives");
        PlayerPrefs.SetInt("Lives", l - 1); // decrease lives by one
        Debug.Log("LOSE");

        resultTextObj.SetActive(true);
        resultTMP.text = "THATS A SHAME";

        resultsBackdropObj.SetActive(true);

        StartCoroutine(WaitToLoad(1)); // wait to load scene 1 (in between scene)
    }


    IEnumerator WaitToLoad(int scene)
    {
        float waitTime;
        if (transDurr >= 0) waitTime = transDurr;
        else waitTime = 1;

        yield return new WaitForSeconds(waitTime); // wait 1 sec
        SceneManager.LoadScene(scene); // load scene
    }

    public void PauseTimer(bool isPaused)
    {
        paused = isPaused;
    }
}
