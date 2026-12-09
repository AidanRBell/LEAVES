using UnityEngine;
using System.Collections;
using System.Xml.Schema;

public class Fly : MonoBehaviour
{
    public int flyID = -1;
    public FlyManager flyManager;
    public Vector2 startPos, direction;

    Vector2 velocity = Vector2.zero;

    Rigidbody2D body;

    float leftMax, rightMax, upMax, downMax,
        dirX, dirY;

    bool dying = false;
    public float shrinkSpeed;
    Vector3 shrinkSpeedVec;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(RunAfterFlyManager());

        body = GetComponent<Rigidbody2D>();

        leftMax = flyManager.leftBoundary();
        rightMax = flyManager.rightBoundary();
        upMax = flyManager.upBoundary();
        downMax = flyManager.downBoundary();

        //Debug.Log($"left={leftMax}, right={rightMax}, up={upMax}, down={downMax}");


    }

    IEnumerator RunAfterFlyManager()
    {
        yield return new WaitUntil(() => flyID > -1); // wait until Fly Manager changes the number of flies

        transform.position = startPos; // set our starting position as startPos
        dirX = Mathf.Abs(direction.x);
        dirY = Mathf.Abs(direction.y);
        flipSprite();
        shrinkSpeedVec = new Vector3(shrinkSpeed, shrinkSpeed, 0);
    }

    // Update is called once per frame
    void Update()
    {

        if (dying)
        {
            body.linearVelocity = Vector2.zero;
            if (transform.localScale.x > 0.05f)
                transform.localScale -= shrinkSpeedVec * Time.deltaTime;
            else
                flyManager.disableFly(flyID);
        }
        else
        {
            body.linearVelocity = direction;
            CheckBoundaries();
        }
    }

    void CheckBoundaries()
    {
        if (transform.position.x <= leftMax)
        {
            direction = new Vector2(dirX, direction.y);
            flipSprite();
        }
        else if (transform.position.x >= rightMax)
        {
            direction = new Vector2(-dirX, direction.y);
            flipSprite();
        }
        else if (transform.position.y <= downMax)
            direction = new Vector2(direction.x, dirY);
        else if (transform.position.y >= upMax)
            direction = new Vector2(direction.x, -dirY);

    }

    public void Die()
    {
        dying = true;
        flyManager.considerFlyDead(flyID);
    }

    private void flipSprite()
    {
        if (direction.x < 0)
            GetComponent<SpriteRenderer>().flipX = false;
        else
            GetComponent<SpriteRenderer>().flipX = true;

        //transform.localScale = new Vector3(x * transform.localScale.x, transform.localScale.y, 1);
    }
}
