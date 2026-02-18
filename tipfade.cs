using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tipfade : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(fade());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator fade()
    {
        yield return new WaitForSeconds(3);
        gameObject.SetActive(false);
    }
}
