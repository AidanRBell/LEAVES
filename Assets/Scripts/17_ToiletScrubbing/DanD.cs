using System;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.Splines;
using UnityEngine.UIElements;

public class DanD : MonoBehaviour
{
    public float splineDurr;

    bool clockwise = true;
    float progress = 0;
    [SerializeField] float lil = 0.05f;

    [SerializeField] float normalizedTime;


    [SerializeField] bool justSwitchedDir = false;

    [SerializeField] LayerMask pissLayer;

    [SerializeField] SplineContainer clockwiseSpline, counterClockwiseSpline;
    SplineAnimate splineAnim;

    Rigidbody2D body;
    Animator anim;

    PlayerControls controls;
    bool action;
    Vector2 analogInput = Vector2.zero;

    private void Start()
    {
        SplineUtility.ReverseFlow(counterClockwiseSpline.Spline);

        splineAnim = GetComponent<SplineAnimate>();
        splineAnim.Play();

        splineAnim.Duration = splineDurr;

        anim = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        normalizedTime = splineAnim.NormalizedTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((pissLayer & (1 << collision.gameObject.layer)) != 0)
            collision.GetComponent<PissDroplet>().Scrub();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (justSwitchedDir && (pissLayer & (1 << collision.gameObject.layer)) != 0)
            collision.GetComponent<PissDroplet>().Scrub();
    }

    void SwitchDirection(InputAction.CallbackContext context)
    {
        clockwise = !clockwise;
        
        splineAnim.Pause();

        float n = splineAnim.NormalizedTime;
        float adjustedProgress;

        if (clockwise)
        {
            progress = (progress - (n + lil)) % 1;
            adjustedProgress = progress;
            splineAnim.Container = clockwiseSpline;
        }
        else
        {
            progress = (progress + (n + lil)) % 1;
            adjustedProgress = 1 - progress;
            splineAnim.Container = counterClockwiseSpline;
        }

        splineAnim.StartOffset = adjustedProgress;
        splineAnim.Restart(true);
        splineAnim.Play();

        StartCoroutine(ResetPissOverlapTrigger());
    }

    IEnumerator ResetPissOverlapTrigger() // sets justSwitchedDir true for exactly 1 FixedUpdate frame
    {
        justSwitchedDir = true;

        yield return new WaitForFixedUpdate();
        justSwitchedDir = false;
    }


    private void OnEnable()
    {
        enableControls();
    }

    private void OnDisable()
    {
        disableControls();
    }

    private void enableControls()
    {
        controls = new PlayerControls();
        controls.Enable();

        controls.Player.Action.performed += SwitchDirection;
    }

    private void disableControls()
    {
        controls.Player.Action.performed -= SwitchDirection;

        controls.Disable();
    }
}
