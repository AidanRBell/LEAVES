using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.UI;

public class AlternateMultipleImagePart : MonoBehaviour
{
    [SerializeField] Sprite[] sprites;

    Image image;

    void Start()
    {
        image = GetComponent<Image>();
    }

    public void SetSprite(int index)
    {
        image.sprite = sprites[index];
    }
}

