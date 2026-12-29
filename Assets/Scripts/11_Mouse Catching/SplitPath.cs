using Unity.VisualScripting;
using UnityEngine;

public class SplitPath : MonoBehaviour
{
    public int[] neighbours;

    // Returns a random neighbour, not caring about the previous space.
    // Used at the start
    public int RandomNeighborIndex()
    {
        return neighbours[Random.Range(0, neighbours.Length)]; // random indexInMGOrder of a neighbour
    }

    /**
     * Returns a random neighbours indexInMGOrder
     * If the random indexInMGOrder chosen is the same as the previous (prev) indexInMGOrder the mouse just came from either
     *      - canRepeat = true, then a coin flip is done to determine if we repeat the space or not
     *      - canRepeat = false, then the proceeding neighbour is chosen.
     */
    public int RandomNeighborIndex(int prev, bool canRepeat)
    {
        int r = Random.Range(0, neighbours.Length);

        if (neighbours[r] == prev)
        {
            if (!canRepeat || Random.Range(0,2) == 0) // if prev space cant be repeated or can but loses coin flip
                r = (r + 1) % neighbours.Length;
        }
        
        return neighbours[r];
    }
}
