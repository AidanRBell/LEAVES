using UnityEngine;

public class BottomlessPit : MonoBehaviour
{
    [SerializeField] MinigameManager minigameManager;
    [SerializeField] LayerMask onionLayer;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((onionLayer & (1 << collision.gameObject.layer)) != 0)
        {
            Debug.Log("got fucked in 1/2");
            //minigameManager.LoseCondition();
        }
    }


}
