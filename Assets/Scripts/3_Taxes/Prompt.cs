using UnityEngine;
using TMPro;
using System.IO;

public class Prompt : MonoBehaviour
{
    TextMeshPro promptText;

    int[] equation = { -1, -1, -1 };
    string equationString = "";

    [SerializeField] PlayerAnswer playerAnswerScript;

    void Start()
    {
        promptText = GetComponent<TextMeshPro>();

        SetRandomEquation();
        SetEquationText();
    }

    public void SetRandomEquation()
    {
        string path = Application.dataPath + "/Scripts/3_Taxes/ValidTaxEquations.txt";


        string[] lines = File.ReadAllLines(path);
        int r = Random.Range(0, lines.Length-1);

        string[] valueStrings = lines[r].Split(",");

        for (int i = 0; i <= 2; i++)
            equation[i] = int.Parse(valueStrings[i]);

        playerAnswerScript.actualAnswer = equation[2];
    }

    public void SetEquationText()
    {
        Color c = new Color(193/256, 56/256, 113/256); // your RGB
        string magenta = ColorUtility.ToHtmlStringRGB(c);

        string coloredText = $"<color=#5851CD>{equation[0]}</color>" + "% of " + $"<color=#5851CD>{equation[1]}</color>";

        promptText.text = coloredText;
    }


}
