using JetBrains.Annotations;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MouseManager : MonoBehaviour
{
    [SerializeField] Mouse[] mice; // size = 10
    [SerializeField] SplitPath[] splitPaths; // size = 6
    [SerializeField] float moveTime;
    [SerializeField] float mouseDelay = 0.1f;

    int prev, next;
    bool canRepeat = true;


    [SerializeField] float mouseShowDurration = 0.3f,
                           mouseHiddenDurration = 2.7f;
    [SerializeField] Color translucent;
    float showTimer;
    bool isShowingMouse = false;

    public enum MiceState
    {
        running,
        freeze,
        caught,
        notCaught
    }
    MiceState state;

    private void Start()
    {
        state = MiceState.running;
        InitializeMice();

        HideLeaderSilhouette();
    }

    private void FixedUpdate()
    {
        if (state == MiceState.running)
        {
            if (showTimer > 0)
                showTimer -= Time.fixedDeltaTime;
            else if (isShowingMouse)
                HideLeaderSilhouette();
            else
                ShowLeaderSilhouette();
        }
    }

    void InitializeMice()
    {
        int i = 0;

        prev = Random.Range(0, splitPaths.Length);
        next = splitPaths[prev].RandomNeighborIndex();

        mice[0].isLeader = true;
        foreach(Mouse mouse in mice)
        {
            mouse.transform.position = splitPaths[prev].transform.position;

            mouse.prev = mouse.transform.position;
            mouse.next = splitPaths[next].transform.position;

            mouse.id = i;
            mouse.moveDurr = moveTime;
            mouse.delay = mouseDelay * i;

            i++;
        }

    }

    public void NewPath()
    {
        int n;
        n = splitPaths[next].RandomNeighborIndex(prev, canRepeat);
        if (n == prev) canRepeat = false;
        
        prev = next;
        next = n;

        foreach (Mouse mouse in mice)
            mouse.pathQueue.Enqueue(splitPaths[next].transform.position);
    }

    public void DetectedMice(bool caughtAFucker)
    {
        if (caughtAFucker)
        {
            state = MiceState.caught;
            Debug.Log("MICE WERE CAUGHT");
        }
        else
        {
            state = MiceState.notCaught;
            Debug.Log("PLAYER IS SLOW");
        }
    }

    public void FreezeMice()
    {
        state = MiceState.freeze;

        foreach (Mouse mouse in mice)
            mouse.Freeze();
    }

    private void ShowLeaderSilhouette()
    {
        isShowingMouse = true;
        showTimer = mouseShowDurration;

        SpriteRenderer mouseSpriteRend = mice[0].GetComponent<SpriteRenderer>();
        mouseSpriteRend.color = translucent;
        mouseSpriteRend.sortingOrder = 15;

        mice[0].ToggleSilhouette(true);
    }

    private void HideLeaderSilhouette()
    {
        isShowingMouse = false;
        showTimer = mouseHiddenDurration;

        SpriteRenderer mouseSpriteRend = mice[0].GetComponent<SpriteRenderer>();
        mouseSpriteRend.color = Color.white;
        mouseSpriteRend.sortingOrder = mice[0].layerOrder;

        mice[0].ToggleSilhouette(false);
    }
}
