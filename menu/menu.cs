using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class menu : MonoBehaviour
{
    public GameObject background;
    public GameObject talkUI;
    public Animator animator;
    public GameObject startButton;
    public void GameStart()
    {
        startButton.SetActive(false);
        animator.SetTrigger("end");
        StartCoroutine(anim());
    }

    public void ExitGame()
    {
        Application.Quit();
    }
    IEnumerator anim()
    {
        yield return new WaitForSeconds(1);
        animator.SetTrigger("start");
        background.SetActive(true);
        talkUI.SetActive(true);
    }
}
