using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hang : MonoBehaviour
{
    private Rigidbody2D rb;
    void Start()
    {
        //rb = GameObject.Find("player").GetComponent<Rigidbody2D>();
        rb=GetComponent<Rigidbody2D>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.tag == "point")
        {
            rb.bodyType=RigidbodyType2D.Static;
        }

    }
}
