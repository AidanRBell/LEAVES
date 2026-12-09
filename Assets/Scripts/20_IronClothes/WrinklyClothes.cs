using UnityEngine;

public class WrinklyClothes : MonoBehaviour
{
    [SerializeField] Wrinkle[] wrinkles;

    private void Start()
    {
        for (int i = 0; i < wrinkles.Length; i++)
        {
            wrinkles[i].id = i;
        }
    }

    public void DeactivateWrinkle(int wrinkleID)
    {
        wrinkles[wrinkleID].gameObject.SetActive(false);
    }
}
