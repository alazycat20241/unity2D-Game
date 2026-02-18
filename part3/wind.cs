using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class wind : MonoBehaviour
{
    public float windForce = 10f;
    [Tooltip("风力作用范围")]
    public Vector2 windAreaSize = new Vector2(5f, 2f);
    [Tooltip("是否显示风力区域调试框")]
    public bool showDebugArea = true;

    public float resistanceFactor = 0.2f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        rb.AddForce(Vector2.left * windForce, ForceMode2D.Force);
        // 根据当前速度施加阻力(模拟空气阻力)
        Vector2 resistanceForce = -rb.velocity * resistanceFactor;
        rb.AddForce(resistanceForce);
    }
  
        
    

}
