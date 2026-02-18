using System.Collections;
using System.Collections.Generic;
using System.Timers;
using System.Xml;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;

public class boat : MonoBehaviour
{
    [SerializeField]private float speed;
    [SerializeField] private Transform endpoint;
    bool canmove;
    void Start()
    {
        canmove = false;
    }

    
    void Update()
    {
        if (canmove)
        {
            transform.position =Vector2.MoveTowards(transform.position,endpoint.position,speed*Time.deltaTime);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            canmove = true;
            collision.transform.parent = this.transform;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        collision.transform.parent = null;
    }
}
