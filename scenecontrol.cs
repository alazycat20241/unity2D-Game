using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class scenecontrol : MonoBehaviour
{
    public static scenecontrol Instance;
    [SerializeField] Animator animator;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        //SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // 外部调用，切换到下一关
    public void ReachEndPoint()
    {
        StartCoroutine(LoadLevel());
    }

    IEnumerator LoadLevel()
    {
        animator.SetTrigger("end");
        yield return new WaitForSeconds(1);
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
        nextSceneIndex = 0; // 循环到第一个场景
        }
        SceneManager.LoadSceneAsync(nextSceneIndex); // 加载下一场景
        animator.SetTrigger("start");
    }

    private void OnDestroy()
    {
        //SceneManager.sceneLoaded -= OnSceneLoaded; // 避免内存泄漏
    }
}
