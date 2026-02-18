using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bigrock : MonoBehaviour
{
    //音效
    public AudioClip boom;
    public GameObject fire;

    public GameObject A;
    public GameObject B;
    public GameObject C;
    public GameObject D;
    public GameObject smallrockD;
    public GameObject smallrockE;
    public GameObject smallrockF;
    public Transform targetA;    // 物体A的Transform
    public Transform targetB;    // 物体B的Transform
    public GameObject firegun;
    public float tolerance = 0.1f; // 允许的误差范围
    public float requiredDuration = 3f; // 需要保持重合的时间

    private bool _isAligned = false;
    private float _alignmentTimer = 0f;

    void Start()
    {
        A.SetActive(false);
        B.SetActive(false);
        C.SetActive(false);
        smallrockD.SetActive(false);
        smallrockE.SetActive(false);
        smallrockF.SetActive(false);
    }


    void Update()
        {
       
            // 计算横坐标差值
            float xDifference = Mathf.Abs(targetA.position.x - targetB.position.x);

            // 判断是否在误差范围内
            bool currentAlignment = xDifference <= tolerance;

            // 状态机逻辑
            if (currentAlignment)
            {
                if (!_isAligned)
                {
                    // 开始新的对齐计时
                    _isAligned = true;
                    _alignmentTimer = 0f;
                }
                else
                {
                    // 持续计时
                    _alignmentTimer += Time.deltaTime;

                    // 达到要求时间触发事件
                    if (_alignmentTimer >= requiredDuration)
                    {
                        HandleAlignmentComplete();
                        ResetTimer();
                    }
                }
            }
            else
            {
                if (_isAligned)
                {
                    // 对齐状态中断
                    ResetTimer();
                }
            }
        }

        void ResetTimer()
        {
            _isAligned = false;
            _alignmentTimer = 0f;
        }

        void HandleAlignmentComplete()
        {
            firegun.SetActive(false);
            AudioSource.PlayClipAtPoint(boom,transform.position);
            fire.SetActive(true);
            A.SetActive(false);
            B.SetActive(false);
            C.SetActive(false);
            D.SetActive(false);
            smallrockD.SetActive(true);
            smallrockE.SetActive(true);
            smallrockF.SetActive(true);
            StartCoroutine(destroyrock());
            // 后续操作
        }

        // 可视化调试
        void OnDrawGizmosSelected()
        {
            if (targetA && targetB)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(targetA.position, targetB.position);

                Gizmos.color = _isAligned ? Color.green : Color.red;
                Gizmos.DrawWireSphere(targetA.position, 0.3f);
                Gizmos.DrawWireSphere(targetB.position, 0.3f);
            }
        }

    IEnumerator destroyrock()
    {
        yield return new WaitForSeconds(1);
        gameObject.SetActive(false);
    }
}
