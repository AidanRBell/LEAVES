using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;

public class Dish : MonoBehaviour
{
    float speed, bounceHeight;
    float maxSpeedDiff, maxBounceDiff;

    public DishManager dishManager;

    Rigidbody2D body;

    bool inDishWasher = false, hitGround = false;


    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!inDishWasher)
        {
            if (collision.gameObject.tag == "Dish Washer")
            {
                inDishWasher = true;
            }
            else if (collision.gameObject.tag == "Stage")
            {
                dishManager.DishFell(); // if Dish hits the stage, manager is notified => Lose Condition
            }
        }
    }

    public void GetBoosted()
    {
        Debug.Log(name + " is getting boosted");

        body.linearVelocity = new Vector2(speed * 1.5f, 0); // initial boost
    }

    public void BounceUp()
    {
        float rS = Random.Range(-maxSpeedDiff, maxSpeedDiff);
        float rB = Random.Range(-maxBounceDiff, maxBounceDiff);

        body.linearVelocity = new Vector2(speed + rS, bounceHeight + rB);
    }

    public void initialize(float speed, float bounceHeight)
    {
        this.speed = speed;
        this.bounceHeight = bounceHeight;
    }

    public void SetRandomDishSprite(Sprite sprite)
    {
        GetComponent<SpriteRenderer>().sprite = sprite;
    }


    public void setMaxSpeedDifferences(float speedDiff, float bounceDiff)
    {
        maxSpeedDiff = speedDiff;
        maxBounceDiff = bounceDiff;
    }


}
