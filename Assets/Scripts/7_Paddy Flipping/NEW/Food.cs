using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;
using UnityEngine.UI;
using UnityEngine.Rendering;

public class Food : MonoBehaviour
{
    public bool TESTING;

    public int id;
    public bool isCooking = true;
    public int cookLevel;
    public float[] cookSpeeds = new float[3];
    public float cookTimer;
    [SerializeField] FoodManager foodManager;
    [SerializeField] LayerMask spatulaLayer;

    private int defaultSpriteOrder, pickedUpSpriteOrder = 11;


    Animator anim;
    SpriteRenderer spriteRenderer;

    Vector2 spatOffset;

    private void Start()
    {
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        defaultSpriteOrder = spriteRenderer.sortingLayerID;
    }

    private void Update()
    {
        if (TESTING) return;

        if (isCooking)
        {
            if (cookTimer <= 0)
                IncreaseCookLevel();
            else
                cookTimer -= Time.deltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((spatulaLayer & (1 << collision.gameObject.layer)) != 0) // if collision object has a layer in the spatula layer mask
            foodManager.FoodIsOverlapingSpatula(id); // informs Food Manager that this food is overlapping with the spatula
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if ((spatulaLayer & (1 << collision.gameObject.layer)) != 0) // if collision object has a layer in the spatula layer mask
            foodManager.FoodIsNoLongerOverlappingSpatula(id); // informs Food Manager that this food is NO LONGER overlapping with the spatula
    }

    public void PickUpFood(Vector2 spatPos)
    {
        spatOffset = (Vector2) transform.position - spatPos;
        SetSpriteLayerOrder(pickedUpSpriteOrder); // have the food appear above the spatula
        isCooking = false;
    }

    public void PutOnGriddle()
    {
        transform.localScale = Vector3.one;
        SetSpriteLayerOrder(defaultSpriteOrder);
        isCooking = true;
    }

    public void Plate()
    {
        transform.localScale = Vector3.one;
        foodManager.FoodPlated(id);
        isCooking = false;
    }

    public void IncreaseCookLevel()
    {
        cookLevel++;

        anim.SetInteger("CookLevel", cookLevel);

        if (cookLevel >= 3) // food is burnt
        {
            foodManager.FoodBurned(id);
            isCooking = false;
        }
        else
            cookTimer = cookSpeeds[cookLevel];

        Debug.Log($"{gameObject.name}'s cook level = {cookLevel}, and cook timer = {cookTimer}");
    }

    public void UpdatePosition(Vector2 spatPos)
    {
        transform.position = spatPos + spatOffset;
    }

    public void UpdateScale(float scale)
    {
        transform.localScale = new Vector3(scale, scale, scale);
    }

    public void SetSpriteLayerOrder(int layerOrder)
    {
        spriteRenderer.sortingOrder = layerOrder;
    }
}