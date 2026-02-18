using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class player0 : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed;
    private float inputX, inputY;

    public GameObject completionText; // 完成提示文字
    public GameObject completionText2;
    public GameObject talkUI;
    private Animator animator;
    public GameObject Door;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator= GetComponent<Animator>();
    }


    void Update()
    {
        inputX = Input.GetAxisRaw("Horizontal");
        Vector2 input = new Vector2(inputX, rb.velocity.y).normalized;;
        rb.velocity = new Vector2(inputX * speed, rb.velocity.y);

        if (input.magnitude>0)
        {
            animator.SetFloat("horizontal", inputX);
            animator.SetBool("iswalk",true);
        }
        else
        {
            animator.SetBool("iswalk",false);
        }

        DestroyText();
    } 
    void DestroyText()
    {
        if (GameObject.FindGameObjectsWithTag("pick1").Length == 1)
        {
            GameObject gameObject = completionText.gameObject;
            if (gameObject)
            {
                gameObject.SetActive(true);
                StartCoroutine(Destroy());
            }
        }
        if (GameObject.FindGameObjectsWithTag("pick1").Length == 0)
        {
            GameObject gameObject = completionText2.gameObject;
            if (gameObject)
            {
                gameObject.SetActive(true);
                Door.SetActive(false);
            }
        }
    }
    
    IEnumerator Destroy()
    {
        yield return new WaitForSeconds(2);
        Destroy(completionText);
        talkUI.SetActive(true);
    }
}
