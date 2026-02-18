using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class lightning : MonoBehaviour
{
    public Light2D lightningLight;
    public Color[] flashColors = {
        new Color(0.6f, 0.8f, 1f),   // 淡蓝
        new Color(1f, 1f, 1f),       // 纯白
        new Color(0.8f, 0.5f, 1f)    // 淡紫
    };

    void Start()
    {
        if (lightningLight == null)
            lightningLight = GetComponent<Light2D>();
        StartCoroutine(RandomLightning());
    }

    System.Collections.IEnumerator RandomLightning()
    {
        while (true)
        {
            float delay = Random.Range(1f, 5f); // 下次闪电的等待时间
            yield return new WaitForSeconds(delay);

            // 随机闪电次数（1~3次）
            int flashCount = Random.Range(1, 4);
            for (int i = 0; i < flashCount; i++)
            {
                // 随机选择颜色
                lightningLight.color = flashColors[Random.Range(0, flashColors.Length)];
                lightningLight.intensity = Random.Range(2f, 5f); // 高强度闪光
                lightningLight.enabled = true;

                // 闪光持续时间极短（模拟闪电）
                yield return new WaitForSeconds(Random.Range(0.02f, 0.1f));
                lightningLight.enabled = false;

                // 两次闪光之间的间隔
                yield return new WaitForSeconds(Random.Range(0.05f, 0.2f));
            }
        }
    }
}

