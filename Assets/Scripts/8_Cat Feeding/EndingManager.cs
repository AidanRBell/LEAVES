using Unity.VisualScripting;
using UnityEngine;

public class EndingManager : MonoBehaviour
{
    [SerializeField] MinigameManager minigameManager;
    [SerializeField] Peanea peanea;
    [SerializeField] Cashmere cashmere;
    [SerializeField] GameObject[] peaneaPeices;
    [SerializeField] GameObject[] nuts;

    public float waitTime;
    bool won = false, over = false;
    float timer;

    private void Update()
    {
        if (won)
        {
            if (timer < waitTime)
                timer += Time.deltaTime;
            else if (!over)
            {
                over = true;
                EndMinigame();
            }
        }
    }

    public void GoodEnding()
    {
        won = true;
        minigameManager.PauseTimer(true);
        
        peanea.gameObject.SetActive(false);

        foreach (GameObject peice in peaneaPeices)
            peice.SetActive(true);

        foreach (GameObject nut in nuts)
            nut.SetActive(true);
    }

    public void BadEnding()
    {
        minigameManager.LoseCondition(1.3f);
    }

    public void EndMinigame()
    {
        minigameManager.WinCondition(0.3f);
    }
}
