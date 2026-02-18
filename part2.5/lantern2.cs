using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEditor.Rendering;

//using System.Drawing;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class lantern2 : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed;
    private float inputX, inputY;

    //熄灭
    public Light2D light2D;
    public float minIntensity = 0.1f;
    public float maxIntensity = 1f;
    public float cycleDuration; // 一个完整周期的时间
    private float timer = 0f;
    private bool isIncreasing = false; // 当前是否在增加阶段

    //拾取
    public float upwardForce;  // 向上的力大小
    public pickrock Pickrock1;
    public pickrock Pickrock2;
    public pickrock Pickrock3;
    public GameObject fire;
    private float count;

    public bool canMove;

    //音效
    public AudioClip arrow;
    
    private Light2D targetLight; //光色

    //假装光移动
    public GameObject light1;
    public GameObject light2;
    [SerializeField] private MonoBehaviour bigrock;//禁用爆炸脚本

    //anim
    private Animator animator;

    void Start()
    {
        count = 0;
        canMove = true;
        animator = GetComponent<Animator>();
        targetLight = GetComponent<Light2D>();
        rb = GetComponent<Rigidbody2D>();
        fire.SetActive(false);
    }

    void Update()
    {
        if(canMove)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            inputX = Input.GetAxisRaw("Horizontal");
            inputY = Input.GetAxisRaw("Vertical");
            Vector2 input = new Vector2(inputX, inputY).normalized;
            rb.velocity = input * speed;

            if (input.magnitude > 0)
            {
                animator.SetBool("iswalk", true);
            }
            else
            {
                animator.SetBool("iswalk", false);
            }

        }
        else
        {
            rb.bodyType = RigidbodyType2D.Static;
        }

        //熄灭
        // 更新计时器
        timer += Time.deltaTime;

        // 计算当前半周期的进度 (0到1之间)
        float halfCycleDuration = cycleDuration / 2f;
        float phaseProgress = (timer % halfCycleDuration) / halfCycleDuration;

        // 判断当前是增加还是减少阶段
        isIncreasing = (timer % cycleDuration) >= halfCycleDuration;

        // 计算灯光强度
        float intensity;
        if (isIncreasing)
        {
            // 增加阶段：从0到10
            intensity = Mathf.Lerp(minIntensity, maxIntensity, phaseProgress);
        }
        else
        {
            // 减少阶段：从10到0
            intensity = Mathf.Lerp(maxIntensity, minIntensity, phaseProgress);
        }
        light2D.intensity = intensity;
        // 控制移动
        if (intensity <= 0.5) // 接近0时
        {
            canMove = false;
        }
        else
        {
            canMove = true;
        }

        //换色
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            targetLight.color = new Color32(255, 185, 70, 255); //红色

        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            targetLight.color = new Color32(0, 155, 35, 255); //绿色

        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            targetLight.color = new Color32(0, 35, 255, 255); //蓝色

        }

        if (Pickrock1.follow|| Pickrock2.follow|| Pickrock3.follow)
        {
            speed = 5;
        }
            
        if (Pickrock1.getit||Pickrock2.getit||Pickrock3.getit) {
            rb.AddForce(Vector2.up * 50f, ForceMode2D.Impulse);
        }

        if (count == 3)
        {
            fire.SetActive(true);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "arrow")
        {
            Pickrock1.getit = false;
            Pickrock2.getit = false;
            Pickrock3.getit = false;
            Vector2 newVelocity = new Vector2(rb.velocity.x, 0);
            rb.velocity = newVelocity;
            speed += 2;
            AudioSource.PlayClipAtPoint(arrow,transform.position);
            count += 1;
            Destroy(collision.gameObject);
        }

        if (collision.tag == "light")
        {
            light1.SetActive(true);
            light2.SetActive(true);
            bigrock.enabled = true;
        }
    }

}
