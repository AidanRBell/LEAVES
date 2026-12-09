using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class LaundryBin : MonoBehaviour
{
    [TagSelector] public string lightClothesTag, darkClothesTag;
    [SerializeField] bool isLight = true;

    public MinigameManager minigameManager;
    public ClothesManager clothesManager;

    List<string> collectedClothesNames = new List<string>();

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag(lightClothesTag)) // clothes are light
        {
            if (isLight) // clothes = bin = light
            {
                Debug.Log("clothes = bin = light");
                if (!collectedClothesNames.Contains(collision.gameObject.name))
                {
                    collectedClothesNames.Add(collision.gameObject.name);
                    clothesManager.ClothingCollected();
                }
            }
            else // clothes = light, but bin = dark
            {
                Debug.Log("clothes = light, but bin = dark");
                minigameManager.LoseCondition();
            }
        }
        else if (collision.CompareTag(darkClothesTag)) // clothes are dark
        {
            if (!isLight) // clothes = bin = dark
            {
                Debug.Log("clothes = bin = dark");
                if (!collectedClothesNames.Contains(collision.gameObject.name))
                {
                    collectedClothesNames.Add(collision.gameObject.name);
                    clothesManager.ClothingCollected();
                }
            }
            else // clothes = dark, but bin = light
            {
                Debug.Log("clothes = dark, but bin = light");
                minigameManager.LoseCondition();
            }
        }
        
    }
}
