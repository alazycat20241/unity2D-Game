using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class player : MonoBehaviour
{
    //血条
    public static player instance;
    public bool canMove;

    //熄灭
    public Light2D light2D;
    public float minIntensity = 0.1f;
    public float maxIntensity = 1f;
    public float cycleDuration; // 一个完整周期的时间
    private float timer = 0f;

    //move
    private Rigidbody2D rb;
    public float speed;
    private float inputX, inputY;


    private Light2D targetLight; //光色

    //waterfall
    public GameObject tree1;
    public GameObject tree2;

    bool waterfall = false;
    bool icelock = false;
    bool firegun = true;

    //光移动
    public GameObject light1;
    public GameObject light2;
    public GameObject light3;

    //点灯
    public float interactionRange = 1.5f;
    public LayerMask interactionLayer;
    private player kongming;

    [SerializeField] private MonoBehaviour bigrock;//禁用爆炸脚本
    [SerializeField] private MonoBehaviour pickrock;//禁用拾取脚本
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        instance = this;
        canMove = true;
        //点灯
        kongming = GetComponent<player>();
    }


    void Update()
    {
        if (canMove)
        {
            inputX = Input.GetAxisRaw("Horizontal");
            inputY = Input.GetAxisRaw("Vertical");
            Vector2 input = new Vector2(inputX, inputY).normalized;
            rb.velocity = input * speed * Time.deltaTime;

        }

        //变颜色
        HandleColorSwitch();

        //熄灭
        // 更新计时器
        timer += Time.deltaTime;
        // 如果计时器超过周期时间，重置
        if (timer > cycleDuration)
        {
            timer = 0f;
        }

        // 计算当前周期的进度 (0到1之间)
        float cycleProgress = timer / cycleDuration;

        // 使用正弦函数创建平滑的脉冲效果
        float intensity = Mathf.Lerp(minIntensity, maxIntensity, 1 - cycleProgress);

        // 应用强度
        light2D.intensity = intensity;
        //熄灭不可移动
        if (intensity == 0)
        {
            canMove = false;
        }
        else
        {
            canMove = true;
        }

        //点灯

        if (Input.GetKeyDown(KeyCode.E))
        {
            CheckInteraction();
            //kongming.currentHP = kongming.maxHP + 60f;
            kongming.canMove = true;
        }
    }
    void HandleColorSwitch()
    {
        // 设置颜色（RGBA格式）
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            targetLight.color = new Color(0.9f, 0.3f, 0.2f, 1.0f); //红色
            firegun = true;
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            targetLight.color = new Color(0.6f, 0.8f, 0.3f, 1.0f); //绿色
            waterfall = true;
            firegun = false;
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            targetLight.color = new Color(0.4f, 0.5f, 0.8f, 1.0f); //蓝色
            icelock = true;
            firegun = false;
        }
    }
    void CheckInteraction()
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, interactionRange, interactionLayer);
            foreach (Collider2D collider in colliders)
            {
                fire fishingGame = collider.GetComponent<fire>();
                if (fishingGame != null)
                {
                    return;
                }
            }
        }
    //waterfall
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (waterfall)
        {
            if (collision.tag == "waterfall1")
            {
                Destroy(collision.gameObject, 2f);
                tree1.SetActive(true);
            }

            if (collision.tag == "waterfall2")
            {
                Destroy(collision.gameObject, 2f);
                tree2.SetActive(true);
            }
        }

        if (icelock)
        {
            if (collision.tag == "IceLock")
            {
                Destroy(collision.gameObject, 2f);
            }
        }

        if (firegun)
        {
            if (collision.tag == "Gunpowder")
            {
                Destroy(collision.gameObject, 1f);
            }
        }

        if (collision.tag == "light")
        {
            light1.SetActive(true);
            light2.SetActive(true);
            light3.SetActive(true);
            bigrock.enabled = true;
        }

        //2.5关
        if (collision.tag == "smallrock")
        {
            pickrock.enabled = true;
            speed -= 2;
        }
    }
}