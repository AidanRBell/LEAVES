using System.Collections.Generic;
using UnityEngine;

public class DishWasherLip : MonoBehaviour
{
    List<string> dishNames;
    public Animator lipAnim;

    private void Start()
    {
        dishNames = new List<string>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Dish")
        {
            foreach (string dishName in dishNames)
            {
                if (collision.gameObject.name == dishName)
                    return;
            }
            dishNames.Add(collision.gameObject.name);
            lipAnim.SetTrigger("Hit Dish");
        }
    }
}
