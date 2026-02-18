using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class lantern : MonoBehaviour
{
    //血条
    //public static lantern instance;
    public bool canMove;
    
    //熄灭
    public Light2D light2D;
    public float minIntensity = 0.1f;
    public float maxIntensity = 1f;
    public float cycleDuration; // 一个完整周期的时间
    private float timer = 0f;
    private bool isIncreasing = false; // 当前是否在增加阶段
 
    //move
    private Rigidbody2D rb;
    public float speed;
    private float inputX, inputY;


    private Light2D targetLight; //光色

    //waterfall
    public float detectionRange = 5f; // 检测范围
    public GameObject tree1;
    public GameObject tree2;

    //光移动
    public GameObject light1;
    public GameObject light2;
    public GameObject light3;

    [SerializeField] private MonoBehaviour bigrock;//禁用爆炸脚本

    //anim
    private Animator animator;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();

        targetLight = GetComponent<Light2D>();
        bigrock.enabled = false;

        //instance = this;
        canMove = true;

        // 初始化灯光强度
        //light2D.intensity = maxIntensity;
    }

    void Update()
    {

        if (canMove)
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
        }else
        {
            canMove = true;
        }

        HandleColorSwitch();
    }

    void HandleColorSwitch()
    {
        // 设置颜色（RGBA格式）
        if (Input.GetKeyDown(KeyCode.Alpha1)) { 
            targetLight.color = new Color32(255,185,70,255); //红色
        }
        if (Input.GetKeyDown(KeyCode.Alpha2)) { 
            targetLight.color = new Color32(0,155,35,255); //绿色
        }
        if (Input.GetKeyDown(KeyCode.Alpha3)) { 
            targetLight.color = new Color32(0,35,255,255); //蓝色
        }

        // 检测周围所有带有Collider的物体
        Collider2D[] nearbyColliders = Physics2D.OverlapCircleAll(transform.position, detectionRange);

        foreach (Collider2D col in nearbyColliders)
        {
            // 检查Tag
            if (col.CompareTag("Gunpowder"))
            {
                if (targetLight.color == new Color32(255, 185, 70, 255))
                {
                    Destroy(col.gameObject, 1f);
                }
            }

            if (col.CompareTag("waterfall1"))
            {
                if (targetLight.color == new Color32(0, 155, 35, 255))
                {
                    Destroy(col.gameObject,1f);
                }
            }
            if (col.CompareTag("waterfall2"))
            {
                if (targetLight.color == new Color32(0, 155, 35, 255))
                {
                    Destroy(col.gameObject, 1f);
                    tree2.SetActive(true);
                }
            }

            if (col.CompareTag("IceLock"))
            {
                if (targetLight.color == new Color32(0, 35, 255, 255))
                {
                    Destroy(col.gameObject, 1f);
                }
            }
        }
    }


    //waterfall
    void OnTriggerEnter2D(Collider2D collision)
    {


        if (collision.tag == "light")
        {
            light1.SetActive(true);
            light2.SetActive(true);
            light3.SetActive(true);
            bigrock.enabled = true;
        }

    }

}


        


 

  


