using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pickrock : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private GameObject ceiling;
    [SerializeField] private Transform point;
    [SerializeField] private float offset;
    private Vector3 currentPos;
    private bool isin;

    public bool follow;
    public bool getit;

    public GameObject picktip;

    void Start()
    {
        getit = false;
        isin=false;
        currentPos = transform.position;
    }
    void Update()
    {
        if (isin)
        {
            if (Input.GetKeyDown(KeyCode.P))
            {
                follow = true;
                picktip.SetActive(false);
            }
        }
        if (follow)
        {
            Follow();

            float distance = Vector3.Distance(transform.position, point.position);
            if (distance <= 0.5f)
            {
                currentPos = transform.position;
                transform.position = currentPos; 
                DisableOtherCollider(ceiling);
                getit = true;
                follow = false;
            }
        }
    }

    private void Follow()
    {
        currentPos.x = player.position.x;
        currentPos.y = player.position.y - offset;
        transform.position = currentPos;
    }

    void DisableOtherCollider(GameObject targetObject)
    {
        Collider2D collider = targetObject.GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isin = true;
            picktip.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isin = false;
            picktip.SetActive(false);
        }
    }
}

