using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class DishWasher : MonoBehaviour
{

    public DishManager dishManager;

    List<string> dishNames;

    private void Start()
    {
        dishNames = new List<string>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Dish")
        {
            foreach (string dishName in dishNames)
            {
                if (collision.gameObject.name == dishName)
                    return;
            }

            Debug.Log("Dish collided" + collision.gameObject.name);

            dishNames.Add(collision.gameObject.name);
            dishManager.decreaseDishesLeft();
        }
    }
}
