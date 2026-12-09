using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;
using System.IO;


public class MainMenu : MonoBehaviour
{
    private PlayerControls controls;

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

        controls.Player.Action.performed += Begin;
        controls.Player.Pause.performed += Quit;
    }

    private void disableControls()
    {
        controls.Player.Action.performed -= Begin;
        controls.Player.Pause.performed -= Quit;

        controls.Disable();
    }

    private void Begin(InputAction.CallbackContext context)
    {
        PlayerPrefs.SetInt("Lives", 3);
        PlayerPrefs.SetInt("Streak", 0);

        NewEndlessRun();

        StartCoroutine(WaitToBegin());
    }

    IEnumerator WaitToBegin()
    {
        yield return new WaitForSeconds(1f); // wait 1 sec
        SceneManager.LoadScene(1); // loads the in between scene
    }

    private void Quit(InputAction.CallbackContext context)
    {
        Application.Quit();
    }

    void NewEndlessRun()
    {
        EndlessRun run = new EndlessRun(24,4,0,0);

        string json = JsonUtility.ToJson(run);
        Debug.Log(json);

        File.WriteAllText(Application.dataPath + "/Assets/Scripts/JSON/endlessRun.json", json);
    }

    void NewStoryLevelRun(int level)
    {

    }

}
