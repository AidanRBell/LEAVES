using UnityEngine;

public class PedestrianManager : MonoBehaviour
{
    [SerializeField] Pedestrian[] pedestrians;
    [SerializeField] StrawberryManager strawberryManager;

    [SerializeField] float walkSpeed = 3.0f;

    public float timerMax = 0.4f;
    float timer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = timerMax;

        foreach (Pedestrian p in pedestrians)
            p.walkSpeed = walkSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        TimerLoop();
    }

    bool CheckAllPedestrians()
    {
        foreach (Pedestrian p in pedestrians)
            if (!p.isReading)
                return false;

        return true;
    }

    void TimerLoop()
    {
        if (timer > timerMax)
        {
            timer = 0;
            CheckAllPedestrians();
        }
        else
            timer += Time.deltaTime;
    }


}
