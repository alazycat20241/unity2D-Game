using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class rock : MonoBehaviour
{
    public AudioClip boom;

    void Update()
    {
        GameObject x = GameObject.Find("firegun1");

        // 检查物体是否存在/是否被销毁
        if (x == null)
        {
            AudioSource.PlayClipAtPoint(boom, transform.position);
            StartCoroutine(Destroy());
        }
    }

    IEnumerator Destroy()
    {
        yield return new WaitForSeconds(1);
        gameObject.SetActive(false);
    }
}
