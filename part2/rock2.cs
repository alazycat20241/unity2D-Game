using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rock2 : MonoBehaviour
{
    public AudioClip boom;

    void Update()
    {
        GameObject x = GameObject.Find("firegun2");

        // 检查物体是否存在/是否被销毁
        if (x == null)
        {
            AudioSource.PlayClipAtPoint(boom, transform.position);
            StartCoroutine(Destroy());
        }
    }

    IEnumerator Destroy()
    {
        yield return new WaitForSeconds(boom.length);
        gameObject.SetActive(false);
    }
}
