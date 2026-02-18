using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lightfollow : MonoBehaviour
{

    [SerializeField] private Transform target;
    [SerializeField] private float offset;
    private Vector3 currentPos;    

    void Start()
    {
        currentPos= transform.position;
        offset = currentPos.x - target.position.x;
    }
    void Update()
    {
        //Transform a = GameObject.Find("mirrortrigger").GetComponent<Transform>();
        
        currentPos.x = target.position.x + offset;
        transform.position = currentPos;
        Debug.Log("1");
        
    }
 
}