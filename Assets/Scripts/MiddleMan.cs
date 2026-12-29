using UnityEngine;

public abstract class MiddleMan : MonoBehaviour
{
    protected int difficulty;

    protected MinigameManager minigameManager;

    public abstract void setDifficulty(int diff);

    public void SetMinigameManager(MinigameManager manager)
    {
        minigameManager = manager;
    }

    public abstract void GameConcluded(bool won);
}
