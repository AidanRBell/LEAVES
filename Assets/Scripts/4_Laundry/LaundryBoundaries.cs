using UnityEngine;

public class LaundryBoundaries : MonoBehaviour
{
    [SerializeField] ClothesManager clothesManager;
    [TagSelector] public string lightClothesTag, darkClothesTag;
    bool lostAlready = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == lightClothesTag || collision.gameObject.tag == darkClothesTag)
        {
            lostAlready = true;
            clothesManager.ClothingOutOfBounds();
        }
    }
}
