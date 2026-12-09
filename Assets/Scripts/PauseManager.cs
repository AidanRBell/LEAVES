using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using Unity.VisualScripting;

public class PauseManager : MonoBehaviour
{
    [SerializeField] Button[] buttons;
    int currButton = 0; // 0 = resume, 1 = restart, 2 = main menu

    [SerializeField] GameObject canvas;

    PlayerControls controls;
    bool pausePressed = false, isPaused = false;

    float transDurr = 0.5f;

    private void Start()
    {
        canvas.SetActive(false);
    }

    private void OnEnable()
    {
        enableControls();
    }

    private void OnDisable()
    {
        disableControls();
    }

    void enableControls()
    {
        controls = new PlayerControls();
        controls.Enable();

        controls.Player.Up.performed += MenuUp;
        controls.Player.Down.performed += MenuDown;
        controls.Player.Action.performed += Confirm;
        controls.Player.Pause.performed += PauseButtonPressed;
    }

    void disableControls()
    {
        controls.Player.Up.performed -= MenuUp;
        controls.Player.Down.performed -= MenuDown;
        controls.Player.Action.performed -= Confirm;
        controls.Player.Pause.performed -= PauseButtonPressed;

        controls.Disable();
    }

    void MenuUp(InputAction.CallbackContext context)
    {
        if (!isPaused) return;

        // currButton = (currButton + 1) % 3
        // unhighlight every button but current one
        // highlight current one

        currButton = (currButton + 1) % 3;
    }

    void MenuDown(InputAction.CallbackContext context)
    {
        if (!isPaused) return;

        currButton = (currButton + 1) % buttons.Length;
    }

    void OnlyHighlightThisButton(int buttonToHighlight)
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            //if (i == currButton)
            //    buttons[i].Select();
            //else
            //    buttons[i].Unselect();
        }
    }

    void Confirm(InputAction.CallbackContext context)
    {
        if (!isPaused) return;

        if (currButton == 0)
            Unpause();
        else if (currButton == 1)
            Restart();
        else if (currButton == 2)
            MainMenu();
        else
            Debug.Log("currButton = " + currButton + "; It should only be 0, 1, or 2.");
    }

    void PauseButtonPressed(InputAction.CallbackContext context)
    {
        if (isPaused) // then Unpause
            Unpause();
        else
            Pause();
    }

    public void Pause()
    {
        isPaused = true;
        canvas.SetActive(true);

        Time.timeScale = 0f;
    }

    public void Unpause()
    {
        isPaused = false;
        canvas.SetActive(false);

        Time.timeScale = 1f;
    }
    
    public void Restart()
    {
        // find current scene -> s
        // StartCoroutine(WaitToLoad(s, 0.5f));
    }

    public void MainMenu() // main menu
    {
        StartCoroutine(WaitToLoad(0, 0.5f));
    }

    IEnumerator WaitToLoad(int scene, float waitTime)
    {
        yield return new WaitForSeconds(waitTime); // wait 1 sec
        SceneManager.LoadScene(scene); // load scene
    }

}
