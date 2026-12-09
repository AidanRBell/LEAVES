using Unity.VisualScripting;
using UnityEngine;

public class Car : MonoBehaviour
{
    [SerializeField] CarManager carManager;
    [SerializeField] GameObject frontHitBox;


    public Vector3 driveMovementVec;
    public Vector3 spawnPos;

    public bool isDriving = false, drivingLeft;
    public float xCutoff;
    public int id;

    public void HitAmy()
    {

    }

    private void FixedUpdate()
    {
        if (isDriving)
        {
            if (drivingLeft && transform.position.x < xCutoff
            || !drivingLeft && transform.position.x > xCutoff)
                HitCutOff();
            else
                transform.position += driveMovementVec;
        }
    }

    public void Spawn()
    {
        transform.position = spawnPos;
        frontHitBox.SetActive(true);
        isDriving = true;
    }

    public void HitCutOff()
    {
        isDriving = false;
        frontHitBox.SetActive(false);
        carManager.DeactivateCar(id);
    }

}
