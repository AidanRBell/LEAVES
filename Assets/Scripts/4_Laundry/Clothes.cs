using UnityEngine;

public class Clothes : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Light Clothes") || collision.gameObject.CompareTag("Dark Clothes"))
        {
            Physics.IgnoreCollision(collision.collider, GetComponent<Collider>());
        }
    }
}
