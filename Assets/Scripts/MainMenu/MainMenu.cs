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

        GameData d = new GameData(4);
        d.EraseGameDataJson();
    }

    private void OnDisable()
    {
        disableControls();
    }

    private void OnDestroy()
    {
        
    }

    private void enableControls()
    {
        controls = new PlayerControls();
        controls.Enable();

        controls.Player.Action.performed += PlayEndless;
        controls.Player.Pause.performed += Quit;
    }

    private void disableControls()
    {
        controls.Player.Action.performed -= PlayEndless;
        controls.Player.Pause.performed -= Quit;

        controls.Disable();
    }

    private void PlayEndless(InputAction.CallbackContext context)
    {
        GameData data = new GameData(0);
        data.SaveData();
        int firstMG = data.order.minigameList[0].index + MinigameManager.mGOffset;

        StartCoroutine(WaitToBegin(firstMG, 1f));
    }

    private void PlayLevel(int level)
    {
        GameData data = new GameData(level);
        data.SaveData();
        int firstMG = data.order.minigameList[0].index + MinigameManager.mGOffset;

        StartCoroutine(WaitToBegin(firstMG, 1f));
    }

    IEnumerator WaitToBegin(int firstSceneIndex, float timeToWait)
    {
        yield return new WaitForSeconds(timeToWait); // wait 1 sec
        SceneManager.LoadScene(firstSceneIndex); // loads the in between scene
    }

    private void Quit(InputAction.CallbackContext context)
    {
        Application.Quit();
    }

}
