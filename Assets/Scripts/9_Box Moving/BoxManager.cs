using Unity.VisualScripting;
using UnityEngine;

public class BoxManager : MonoBehaviour
{
    public MinigameManager minigameManager;
    public SpriteRenderer soloBoxSpriteRend;
    
    public Sprite[] soloBoxSpritesRBGY; // minigameList should be RBGY

    public enum BoxColor
    {
        Red, Blue, Green, Yellow
    }
    public BoxColor boxColor;

    private void Start()
    {
        ChooseRandomColor();
    }

    void ChooseRandomColor()
    {
        int r = Random.Range(0,3); // picks random number between 0 and 3

        Debug.Log(r);

        if (r == 0)
            boxColor = BoxColor.Red;
        else if (r == 1)
            boxColor = BoxColor.Blue;
        else if (r == 2)
            boxColor = BoxColor.Green;
        else if (r == 3)
            boxColor = BoxColor.Yellow;

        soloBoxSpriteRend.sprite = soloBoxSpritesRBGY[r];
    }

    /**
     * Called by Onion Guy when it collides with a box protection zone
     * It uses the onion guys position to determine the quadrant its in and if it went to the right one
     */
    public bool ArrivedAtBoxPile(Vector2 onionPos)
    {
        BoxColor onionCurrZone;

        if (onionPos.x < 0) // isOn left side
        {
            if (onionPos.y < 0) // bottom left: red
                onionCurrZone = BoxColor.Red;
            else // top left: blue
                onionCurrZone = BoxColor.Blue;
        }
        else
        {
            if (onionPos.y < 0) // bottom right: yellow
                onionCurrZone = BoxColor.Yellow;
            else // top right: green
                onionCurrZone = BoxColor.Green;
        }

        if (boxColor == onionCurrZone)
        {
            minigameManager.WinCondition();
            return true;
        }

        return false;
    }
    

}
