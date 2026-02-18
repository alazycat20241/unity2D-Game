using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class lantern3 : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed;
    private float inputX, inputY;
    //public static lantern3 instance;
    public bool canMove;

    //熄灭
    public Light2D light2D;
    public float minIntensity = 0.1f;
    public float maxIntensity = 1f;
    public float cycleDuration; // 一个完整周期的时间
    private float timer = 0f;
    private bool isIncreasing = false; // 当前是否在增加阶段

    //动画
    private Animator animator;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        //instance = this;
        canMove = true;
    }

    // Update is called once per frame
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
        }
        else
        {
            canMove = true;
        }
    }
}
