using TMPro;
using UnityEngine;

public class FlashText : MonoBehaviour
{
    public float cycleTime = 2f;
    private bool fadingOut = true;
    private float v;

    private bool currOpac;

    private TextMeshProUGUI txt;
    Color c;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        txt = GetComponent<TextMeshProUGUI>();
        c = txt.color;
    }

    // Update is called once per frame
    void Update()
    {
        fade(fadingOut);
    }

    void fade(bool _fadingOut)
    {
        float desiredOpac;

        if (_fadingOut)
            desiredOpac = 0f;
        else
            desiredOpac = 1f;

        float opac = Mathf.SmoothDamp(txt.color.a, desiredOpac, ref v, cycleTime / 2);

        txt.color = new Color(
            c.r,
            c.g,
            c.b,
            opac
        );

        if (txt.color.a >= 1f) fadingOut = true;
        else if (txt.color.a <= 0f) fadingOut = false;
    }


}
