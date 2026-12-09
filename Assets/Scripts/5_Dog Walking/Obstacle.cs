using UnityEngine;

public class Obstacle : MonoBehaviour
{
    int id;

    [SerializeField] ObstacleManager obstacleManager;
    float despawnPoint; // furthest point (left) until the obstacle should despawn
    public bool moving = false;

    Rigidbody2D body;
    Vector2 velocity; // movement vector

    float spawnX; // spawn point X value
    Vector2 restPos;

    private void Start()
    {
        restPos = transform.position;
        body = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (moving)
            body.linearVelocity = velocity;

        if (transform.position.x <= despawnPoint)
        {
            moving = false;
            body.linearVelocity = Vector2.zero; // stop slid
            transform.position = restPos;

            obstacleManager.deactivateObstacle(id); // tell obstacle manager to deactivate itself
        }
    }

    public void spawn(float speed)
    {
        transform.position = new Vector2(spawnX, transform.position.y);
        velocity = new Vector2(-speed, 0); // initialize moveDurr
        moving = true;
    }

    public void initialize(int _id, float despawnX, float _spawnX)
    {
        id = _id;
        despawnPoint = despawnX;
        spawnX = _spawnX; 
    }
}
