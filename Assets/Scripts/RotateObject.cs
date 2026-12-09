using UnityEditor.ShaderKeywordFilter;
using UnityEngine;

public class RotateObject : MonoBehaviour
{
    [SerializeField] float degreesPerSecond = 450; // degrees per second

    private void FixedUpdate()
    {
        transform.Rotate(0,0,degreesPerSecond * Time.fixedDeltaTime);

        //transform.rotation = Quaternion.Euler(0, 0, transform.rotation.z + degreesPerSecond);
        //if (transform.rotation.z > 360)
        //    transform.rotation = Quaternion.Euler(0, 0, transform.rotation.z - 360);
    }
}
