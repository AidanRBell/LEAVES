using UnityEngine;

public class BounceHitbox : MonoBehaviour
{
    public GameObject bouncer;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Dish")
        {
            bouncer.GetComponent<Animator>().SetTrigger("Bounce");
            collision.GetComponent<Dish>().BounceUp();
        }
    }
}
