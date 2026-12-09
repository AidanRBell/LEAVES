using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;

public class FoodManager : MonoBehaviour
{
    [SerializeField] Food[] foods;
    [SerializeField] GameObject plate;
    [SerializeField] MinigameManager minigameManager;
    [SerializeField] Chef chef;
    int numPlated = 0;

    [SerializeField] float minCookTime, maxCookTime;

    void Start()
    {
        InitializeFoods();
    }

    public void FoodBurned(int id)
    {
        foreach (Food food in foods)
            food.isCooking = false;

        //minigameManager.LoseCondition(3);
    }

    public void FoodPlated(int id)
    {
        numPlated++;
        foods[id].SetSpriteLayerOrder(numPlated);
    }

    void InitializeFoods()
    {
        int i = 0;
        float[] cookSpeeds;

        foreach (Food food in foods)
        {
            cookSpeeds = new float[3];
            food.id = i;

            for (int x = 0; x < cookSpeeds.Length; x++)
                cookSpeeds[x] = Random.Range(minCookTime, maxCookTime);

            food.cookSpeeds = cookSpeeds;

            food.cookTimer = cookSpeeds[0];
            food.cookLevel = 0;

            i++;
        }
    }

    public void FoodIsOverlapingSpatula(int foodID)
    {
        chef.OverlappingFood(foods[foodID]);
    }

    public void FoodIsNoLongerOverlappingSpatula(int foodID)
    {
        chef.NoLongerOverlappingFood(foodID);
    }

}
