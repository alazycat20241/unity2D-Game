using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class music : MonoBehaviour
{
    [Header("音乐配置")]
    public AudioClip music1;
    public AudioClip music2;
    private float index;
    private AudioSource audioSource;

    private static music Instance;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // 初始化音频组件
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.loop = true;
                audioSource.volume = 1.0f;
            }

            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    void Update()
    {
        
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        int sceneIndex = scene.buildIndex;

        // 根据场景索引分组处理
        if (IsGroupA(sceneIndex))
        {
            PlayMusic(music1);
        }
        else if (IsGroupB(sceneIndex))
        {
            PlayMusic(music2);
        }
        else
        {
            Debug.LogWarning($"未配置场景 {sceneIndex} 的音乐规则");
        }
    }

    // 判断是否为组A（场景0125）
    private bool IsGroupA(int index)
    {
        return index <= 2 || index == 5;
    }

    // 判断是否为组B（场景1-5）
    private bool IsGroupB(int index)
    {
        return index == 3 || index == 4 || index == 6;
    }

    // 通用播放方法（带淡入淡出）
    private void PlayMusic(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogError("未分配音乐文件！");
            return;
        }

        if (audioSource.clip != clip)
        {
            StartCoroutine(FadeSwitchMusic(clip));
        }
    }

    private IEnumerator FadeSwitchMusic(AudioClip newClip, float fadeDuration = 0.5f)
    {
        float startVolume = audioSource.volume;

        // 淡出当前音乐
        while (audioSource.volume > 0)
        {
            audioSource.volume -= startVolume * Time.deltaTime / fadeDuration;
            yield return null;
        }

        audioSource.Stop();
        audioSource.clip = newClip;
        audioSource.Play();

        // 淡入新音乐
        while (audioSource.volume < startVolume)
        {
            audioSource.volume += startVolume * Time.deltaTime / fadeDuration;
            yield return null;
        }
    }
}
