using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class UImanager : MonoBehaviour
{
    public Animator transition;

    public float transitionTime = 1f;
    public void loadMainMenu() //start scene
    {
        StartCoroutine(LoadNextLevel(0));
    }

    public void loadTutorial() //tutorial
    {
        StartCoroutine(LoadNextLevel(1));
    }

    public void loadLevel1() //level
    {
        StartCoroutine(LoadNextLevel(2));
    }

    public void loadLevel2() //level
    {
        StartCoroutine(LoadNextLevel(3));
    }

    public void loadEnd() //endscreen
    {
        StartCoroutine(LoadNextLevel(4));
    }

    public void fail() //fail
    {
        StartCoroutine(LoadNextLevel(5));
    }

    public void Exit()
    {
        Application.Quit();
    }

    IEnumerator LoadNextLevel(int LevelIndex)
    {
        transition.SetTrigger("Start");

        yield return new WaitForSeconds(transitionTime);

        SceneManager.LoadScene(LevelIndex);
    }
}
