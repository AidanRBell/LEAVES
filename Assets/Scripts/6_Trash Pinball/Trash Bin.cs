using UnityEngine;

public class TrashBin : MonoBehaviour
{
    public MinigameManager minigameManager;
    public Transform basePoint;
    public float minHeightDiff = 1.0f;
    float baseY;

    bool gameIsDone = false;

    private void Start()
    {
        baseY = basePoint.position.y;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!gameIsDone && collision.gameObject.layer == 18) // trash bag
        {
            Debug.Log("Bag Y = " + collision.transform.position.y + ", Bin Base Y = " + baseY);

            if (collision.transform.position.y > baseY) // bag touched bin, and is above it, and thus inside the bin
            {
                gameIsDone = true;
                minigameManager.WinCondition();
            }
        }
    }
}
