using UnityEngine;

public class Passer : MonoBehaviour
{
    [SerializeField] DishManager dishManager;

    void InformDishManager()
    {
        dishManager.ActivateDish();
    }
}
