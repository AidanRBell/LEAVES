using UnityEngine;
using System.Collections.Generic;
using UnityEditor.ShaderKeywordFilter;

public class MouseDetector : MonoBehaviour
{
    [TagSelector] public string mouseTag;

    public bool DetectThoseFuckingRats()
    {
        PolygonCollider2D hitbox = GetComponent<PolygonCollider2D>();
        
        ContactFilter2D filter = new ContactFilter2D();
        filter.useTriggers = true;
        filter.NoFilter();

        List<Collider2D> collisions = new List<Collider2D>();

        hitbox.Overlap(filter, collisions);

        for (int i = 0; i < collisions.Count; i++)
        {
            if (collisions[i].tag == mouseTag)
                return true;
        }

        return false;
    }

}
