using UnityEngine;

public class DishManager : MonoBehaviour
{
    public float waitPeriod = 5f;
    private float waitTimer = 0f;
    private int dishesInPlay = 0;
    private int dishesUnwashed;

    [SerializeField] float dishSpeed = 1.5f, dishBounceHeight = 5f;

    public float maxDishSpeedDiff, maxDishBounceDiff;

    public GameObject[] dishes;
    public Sprite[] dishSprites;
    public DishWasher dishWasher;
    public MinigameManager minigameManager;
    public Animator passerAnim;


    private bool lost = false;

    public void Start()
    {
        dishesUnwashed = dishes.Length;
        initializeDishes();

        passerAnim.SetTrigger("Pass");
    }

    private void Update()
    {
        if (!lost)
        {
            if (dishesUnwashed <= 0)
                minigameManager.WinCondition();

            if (dishesInPlay < dishes.Length)
            {
                if (waitTimer >= waitPeriod)
                {
                    waitTimer = 0f;
                    passerAnim.SetTrigger("Pass");
                }
                else
                    waitTimer += Time.deltaTime;
            }
        }

    }

    public void decreaseDishesLeft()
    {
        dishesUnwashed--;
    }

    public void ActivateDish()
    {
        dishes[dishesInPlay].GetComponent<Dish>().GetBoosted();

        dishesInPlay++;
        waitTimer = 0f;
    }

    public void DishFell()
    {
        lost = true;
        minigameManager.LoseCondition();
    }

    private void initializeDishes()
    {
        foreach (GameObject dish in dishes)
        {
            Dish dishScript = dish.GetComponent<Dish>();

            dishScript.initialize(dishSpeed, dishBounceHeight);

            dishScript.setMaxSpeedDifferences(maxDishSpeedDiff, maxDishBounceDiff);

            int x = Random.Range(0, dishSprites.Length);
            dishScript.SetRandomDishSprite(dishSprites[x]); // assign random sprite
        }
    }
}
