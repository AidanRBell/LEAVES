using UnityEngine;
using UnityEngine.UIElements;

public class PaddleManager : MonoBehaviour
{ 
    [SerializeField] VinePaddle[] leftPaddles;
    [SerializeField] VinePaddle[] rightPaddles;

    PlayerControls controls;

    bool left, right;
    bool leftStatus = false, rightStatus = false;

    void Start()
    {
        foreach (VinePaddle paddle in leftPaddles)
        {
            paddle.isRightPaddle = false;
        }
        foreach (VinePaddle paddle in rightPaddles)
        {
            paddle.isRightPaddle = true;
        }
    }

    private void OnEnable()
    {
        enableControls();
    }

    private void OnDisable()
    {
        disableControls();
    }

    void Update()
    {
        UpdatePaddles();
    }

    private void enableControls()
    {
        controls = new PlayerControls();
        controls.Enable();

        controls.Player.Left.performed += ctx => left = true;
        controls.Player.Left.canceled += ctx => left = false;

        controls.Player.Right.performed += ctx => right = true;
        controls.Player.Right.canceled += ctx => right = false;
    }

    private void disableControls()
    {
        controls.Player.Left.performed -= ctx => left = true;
        controls.Player.Left.canceled -= ctx => left = false;

        controls.Player.Right.performed -= ctx => right = true;
        controls.Player.Right.canceled -= ctx => right = false;

        controls.Disable();
    }

    void UpdatePaddles()
    {
        if (left != leftStatus) // player either started or stopped holding the left button
        {
            foreach (VinePaddle paddle in leftPaddles)
                paddle.hinge.useMotor = left;

            leftStatus = left;
        }
        if (right != rightStatus) // player either started or stopped holding the left button
        {
            foreach (VinePaddle paddle in rightPaddles)
                paddle.hinge.useMotor = right;

            rightStatus = right;
        }
    }

}
