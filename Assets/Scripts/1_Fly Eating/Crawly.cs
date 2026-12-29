using UnityEngine;
using UnityEngine.UIElements;

public class Crawly : MonoBehaviour
{
    [TagSelector] public string crawlyTag, stageTag, lightbulbTag;

    public bool isLit = false;

    float heightPos;

    int dirWalking = 1;
    [SerializeField] float crawlTime, maxCrawlSpeed, crawlDist;
    Vector2 vel;

    [SerializeField] Transform lightbulbRestPosTransform;
    [SerializeField] Snapper snapper;
    [SerializeField] Vector2 boxSize = new Vector2(1f, 1f);
    Collider2D bulbDetect;

    Vector2 targetDest;

    Rigidbody2D body;
    Animator anim;

    private void Start()
    {
        int r = Random.Range(0,1); // picks either 0 or 1
        if (r == 0) r = -1;
        dirWalking = r;

        heightPos = transform.position.y;

        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        setTargetDest();
    }

    private void FixedUpdate()
    {
        if (!isLit)
        {
            DetectLightbulb();
            Crawl();
        }

        
    }

    private void Update()
    {
        if (!isLit && closeEnough(transform.position, targetDest, 0.05f))
        {
            setTargetDest();
        }
    }

    void Crawl()
    {
        Vector2 nextPos = Vector2.SmoothDamp(transform.position, targetDest, ref vel, crawlTime, maxCrawlSpeed, Time.fixedDeltaTime);
        body.linearVelocity = (nextPos - body.position) / Time.fixedDeltaTime;
    }

    public void turnAround()
    {
        if (isLit)
            return;

        dirWalking = -dirWalking;
        anim.SetInteger("Dir", dirWalking);
        setTargetDest();
    }

    bool DetectLightbulb()
    {
        bulbDetect = Physics2D.OverlapBox(lightbulbRestPosTransform.position, boxSize, 0f);

        //bulbDetect.gameObject.layer

        if (bulbDetect != null && bulbDetect.tag == lightbulbTag)
        {
            BecomeLit(bulbDetect.transform);
            return true;
        }
        return false;
    }

    private void OnDrawGizmos()
    {
        // Green = nothing detected
        // Red = something detected
        Gizmos.color = (bulbDetect != null) ? Color.red : Color.green;

        // Draw the overlap box isOn the XY plane
        Gizmos.DrawWireCube(lightbulbRestPosTransform.position, boxSize);
    }

    void BecomeLit(Transform lightbulb)
    {
        isLit = true;

        snapper.InstallBulb();

        lightbulb.parent = lightbulbRestPosTransform;
        lightbulb.position = lightbulbRestPosTransform.position; // maybe have it smoothDamp to position if it looks too snappy

        anim.SetTrigger("LightUp");
        body.bodyType = RigidbodyType2D.Static;
    }

    void setTargetDest()
    {
        int r = Random.Range(1, 3); // picks either 0 or 1
        if (r == 3) dirWalking = -dirWalking;

        targetDest = new Vector2(transform.position.x + (dirWalking * crawlDist), heightPos);

        anim.SetTrigger("Crawl");
    }

    bool closeEnough(Vector2 v1, Vector2 v2, float maxDiff)
    {
        if (Mathf.Abs(v1.x - v2.x) > maxDiff)
            return false;
        if (Mathf.Abs(v1.y - v2.y) > maxDiff)
            return false;

        return true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == crawlyTag || collision.gameObject.tag == stageTag) // collided with another crawly or one of the boundaryLayer
            turnAround();
        else if (collision.gameObject.tag == lightbulbTag)
        {
            BecomeLit(collision.transform);
        }
    }

}
