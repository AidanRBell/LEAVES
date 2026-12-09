using System.Collections;
using UnityEngine;

public class ScreenButton : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    [SerializeField] Color pressedColor;
    [SerializeField] PlayerAnswer playerAnswer;
    [SerializeField] char c;
    [SerializeField] float waitTime;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void ButtonPressed()
    {
        playerAnswer.Input(c);
        spriteRenderer.color = pressedColor;
        StartCoroutine(WaitThenSetToDefault());
    }

    IEnumerator WaitThenSetToDefault()
    {
        yield return new WaitForSeconds(waitTime);
        spriteRenderer.color = Color.white;
    }

}
