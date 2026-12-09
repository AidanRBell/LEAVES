using TMPro;
using UnityEngine;
using UnityEngine.Windows;

public class PlayerAnswer : MonoBehaviour
{
    [SerializeField] Sprite[] answerDigitSprites;
    [SerializeField] SpriteRenderer tensDigit, onesDigit;

    int answer = -1;
    public MinigameManager minigameManager;

    public int actualAnswer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (answerDigitSprites.Length != 10)
            Debug.LogWarning($"ISSUE: PlayerAnswer has {answerDigitSprites} whereas it should be 10 (0 - 9)");

        UpdateDigitSprites(-1, -1);
    }

    private void AddDigit(int input)
    {
        if (answer == -1) // no answer has been set yet
        {
            answer = input;
            UpdateDigitSprites(-1, input);
            //answerString = answer.ToString();
        }
        else if (0 <= answer && answer <= 9)
        {
            if (answer == 0) // user has inputed 0 just before
            {
                answer = input;
                UpdateDigitSprites(0, input);
                //answerString = "0" + input.ToString();
            }
            else // user inputted 1-9 before
            {
                answer = answer * 10 + input;
                UpdateDigitSprites((int)(answer / 10), answer % 10);
                //answerString = answer.ToString();
            }
        }
        else // In range [10,99]
        // turn answer AB with input C => BC
        {
            answer = ((answer % 10) * 10) + input;
            UpdateDigitSprites((int)(answer / 10), answer % 10);
            //answerString = answer.ToString();
        }

        //answerText.text = answerString;
    }

    private void Delete()
    {
        if (answer >= -1 && answer <= 9)
        {
            answer -= -1;
            UpdateDigitSprites(-1, -1);
        }
        else // In range [10,99]
        // turn answer AB => A
        {
            answer = (int) (answer / 10);
            UpdateDigitSprites(-1, answer);
        }
    }

    private void Enter()
    {
        if (answer == actualAnswer)
            minigameManager.WinCondition();
        else
            minigameManager.LoseCondition();
    }

    private void UpdateDigitSprites(int ten, int one)
    {
        if (ten > 9 || ten < -1 || one > 9 || one < -1)
        {
            Debug.LogWarning($"ISSUE: one of the player answers digits exceeds the range [0,9]. ({ten},{one})");
            return;
        }

        if (ten == -1)
            tensDigit.sprite = null;
        else
            tensDigit.sprite = answerDigitSprites[ten];

        if (one == -1)
            onesDigit.sprite = null;
        else
            onesDigit.sprite = answerDigitSprites[one];
    }

    public void Input(char c) 
    {
        switch (c)
        {
            case '0':
                AddDigit(0);
                break;
            case '1':
                AddDigit(1);
                break;
            case '2':
                AddDigit(2);
                break;
            case '3':
                AddDigit(3);
                break;
            case '4':
                AddDigit(4);
                break;
            case '5':
                AddDigit(5);
                break;
            case '6':
                AddDigit(6);
                break;
            case '7':
                AddDigit(7);
                break;
            case '8':
                AddDigit(8);
                break;
            case '9':
                AddDigit(9);
                break;
            case 'd':
                Delete();
                break;
            case 'e':
                Enter();
                break;

        }
    }
}
