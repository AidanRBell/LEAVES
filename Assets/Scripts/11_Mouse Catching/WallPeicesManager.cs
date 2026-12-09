using UnityEngine;

public class WallPeicesManager : MonoBehaviour
{
    [SerializeField] GameObject border;
    [SerializeField] GameObject[] peices;
    float[] rotateSpeeds;
    public float maxRotateSpeed;

    float peiceMassMaxRand = 0;

    bool areFalling = false;

    private void Start()
    {
        if (peices.Length != 8)
            Debug.LogError("Number of Peices Objects != 8");

        rotateSpeeds = new float[8];

        TogglePeicesAndBorder(false);
    }

    private void FixedUpdate()
    {
        if (areFalling)
            for (int i = 0; i < peices.Length; i++)
                peices[i].transform.Rotate(new Vector3(0, 0, rotateSpeeds[i]));
    }

    private void TogglePeicesAndBorder(bool isOn)
    {
        border.SetActive(isOn);

        foreach (GameObject peice in peices)
            peice.SetActive(isOn);
    }

    public void Break()
    {
        TogglePeicesAndBorder(true);
        areFalling = true;

        int i = 0;
        foreach (GameObject peice in peices)
        {
            // Increases mass by a small random amount
            peice.GetComponent<Rigidbody2D>().mass += Random.Range(0, peiceMassMaxRand);
            // Sets rotationSpeed of this peice to something random
            rotateSpeeds[i] = Random.Range(-maxRotateSpeed, maxRotateSpeed);

            i++;
        }
    }
}
