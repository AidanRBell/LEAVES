using UnityEngine;

public class Griddle : MonoBehaviour
{
    [SerializeField] GameObject[] borders;

    public void ToggleBorders(bool isOn)
    {
        foreach (GameObject border in borders)
            border.SetActive(isOn);
    }

    public bool IsLeftBorder(GameObject obj)
    {
        return obj.name == borders[0].name;
    }
}
