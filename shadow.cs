using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shadow : MonoBehaviour
{
    [SerializeField] private GameObject talkUI;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        StartCoroutine(Destroy() );
    }

    IEnumerator Destroy()
    {
        yield return new WaitForSeconds(5);
        if (Input.GetMouseButtonDown(0)) 
        { 
            talkUI.SetActive(true);
            gameObject.SetActive(false);
        }   
    }
}
