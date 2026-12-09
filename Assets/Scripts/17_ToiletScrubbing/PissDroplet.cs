using UnityEngine;

public class PissDroplet : MonoBehaviour
{
    public int id;

    [SerializeField] PissManager manager;
    public int maxHealth;
    public int health;

    SpriteRenderer spriteRend;

    private void Start()
    {
        spriteRend = GetComponent<SpriteRenderer>();
    }

    public void Scrub()
    {
        if (health <= 0) return;

        health--;
        if (health == 0)
            manager.PissGotScrubbed(id);

        spriteRend.color = new Color(1, 1, 1, (float) health / maxHealth);

    }
}
