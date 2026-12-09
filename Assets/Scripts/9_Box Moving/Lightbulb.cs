using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Tilemaps;

public class Lightbulb : MonoBehaviour
{
    public bool luminated = true;

    [SerializeField] Tilemap woodTilemap;
    [SerializeField] SpriteRenderer[] boxPileSpriteRends;

    [SerializeField] Sprite[] sprites;
    SpriteRenderer spriteRenderer;

    Color translucent;

    public float maxTime = 1f, minTime = 0.3f;
    float timer = 0f, currInterval;


    private void Start()
    {
        if (sprites.Length != 2)
            Debug.Log("Error: there should be two sprites for the lightbulb");

        spriteRenderer = GetComponent<SpriteRenderer>();
        translucent = new Color(1, 1, 1, 0);

        NewCycle();
    }

    private void Update()
    {
        if (luminated)
        {
            if (timer >= currInterval)
                LightOff();
            else
                timer += Time.deltaTime;
        }
        else // not luminated
        {
            if (timer >= currInterval)
                NewCycle();
            else
                timer += Time.deltaTime;
        }
    }

    void setState(bool isOn)
    {
        if (isOn) LightOn();
        else LightOff();
    }

    void LightOff()
    {
        timer = 0;

        luminated = false;
        spriteRenderer.sprite = sprites[0];
        woodTilemap.color = translucent;
        foreach (SpriteRenderer boxPile in boxPileSpriteRends)
            boxPile.color = translucent;
    }

    void LightOn()
    {
        timer = 0;

        luminated = true;
        spriteRenderer.sprite = sprites[1];
        woodTilemap.color = Color.white;
        foreach (SpriteRenderer boxPile in boxPileSpriteRends)
            boxPile.color = Color.white;
    }

    float randomIntervalTime()
    {
        return Random.Range(minTime, maxTime);
    }

    void NewCycle()
    {
        currInterval = randomIntervalTime();
        LightOn();
    }
}
