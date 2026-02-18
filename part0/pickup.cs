using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pickup : MonoBehaviour
{
    public GameObject Text;
    [SerializeField] private float pickupRange = 3f; // 拾取范围
    private GameObject player; // 玩家对象
    [SerializeField] private GameObject pickupPrompt;
    bool IsPlayerInRange;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }


    void Update()
    {
        if (player != null && IsPlayerInRange)
        {
            // 显示提示UI
            pickupPrompt.SetActive(true);
            // 检测按键输入
            if (Input.GetKeyDown(KeyCode.P))
            {
                PickUpItem();
            }
        }
        else
        {
            // 隐藏提示UI（可选）
            //pickupPrompt.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            IsPlayerInRange=true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            IsPlayerInRange = false;
            pickupPrompt.SetActive(false);
        }
    }
    // 检查玩家是否在拾取范围内
    //bool IsPlayerInRange()
    //{
    //float distance = Vector3.Distance(transform.position, player.transform.position);
    //return distance <= pickupRange;
    //}
    // 拾取物品的逻辑
    void PickUpItem()
    {
        // 这里可以添加拾取效果（音效、粒子等）
        // AudioManager.Instance.Play("PickupSound");
        // ParticleSystem pickupEffect = Instantiate(pickupParticle, transform.position, Quaternion.identity);
        pickupPrompt.SetActive(false);
        Text.SetActive(true);
        Destroy(Text, 2f);
        Destroy(gameObject);
    }
        
              
    
    // 可视化拾取范围（仅在编辑器中可见）
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, pickupRange);
    }
}
