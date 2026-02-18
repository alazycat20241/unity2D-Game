using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class fire : MonoBehaviour
{
    public GameObject talkUI;
    public GameObject fishingBarUI; // 钓鱼条UI
    public RectTransform Bar; // 可移动滑块
    public GameObject havefire;//点火之后
    public GameObject tip;

    public Image targetAreaIndicator; // 目标区域指示器
    public float moveSpeed ; // 移动速度
    public float gravity; // 下落速度
    public float successDuration; // 需要保持的成功时间
    public float targetAreaSize; // 目标区域大小

    public bool isPlaying = false;
    public bool isInRange = false;
    private float currentPosition = 0f;
    private float targetPosition = 0f; // 随机目标位置
    private float successTimer = 0f;

    [SerializeField] private GameObject player;

    void Start()
    {
        talkUI.SetActive(false);
        fishingBarUI.SetActive(false);
        targetAreaIndicator.gameObject.SetActive(false);
        havefire.SetActive(false);
        GenerateNewTarget();
    }


    void Update()
    {
        if (isPlaying)
        {
            HandleInput();
            UpdateFishingBar();
            CheckSuccess();
        }
        else if (isInRange)
        { 
            StartFishing();
        }

    }
    void HandleInput()
    {
        if (Input.GetMouseButton(0)||Input.GetKey(KeyCode.Space))
        {
            // 按住空格键上升
            currentPosition += moveSpeed * Time.deltaTime;
        }
        else
        {
            // 松开空格键下落
            currentPosition -= gravity * Time.deltaTime;
        }

        // 限制钓鱼条可动滑块位置
        currentPosition = Mathf.Clamp(currentPosition, -30f, 30f);
    }
    void UpdateFishingBar()
    {
        // 更新可动滑块位置
        Bar.anchoredPosition = new Vector2(0, currentPosition);

        // 更新目标区域指示器位置
        targetAreaIndicator.rectTransform.anchoredPosition = new Vector2(0, targetPosition);
    }

    public bool IsInTargetArea()
    {
        return Mathf.Abs(currentPosition - targetPosition) < targetAreaSize / 2f;
    }

    void CheckSuccess()
    {
        if (IsInTargetArea())
        {
            successTimer += Time.deltaTime;
            if (successTimer >= successDuration)
            {
                FinishFishing(true);
            }
        }
        else
        {
            successTimer = Mathf.Max(0, successTimer - Time.deltaTime * 0.5f);
        }
    }

    void GenerateNewTarget()
    {
        // 随机生成目标区域位置（在钓鱼条的中间60%范围内）
        targetPosition = Random.Range(-5f, 5f);

        // 设置目标区域大小
        targetAreaIndicator.rectTransform.sizeDelta = new Vector2(targetAreaIndicator.rectTransform.sizeDelta.x,targetAreaSize);
    }

    void StartFishing()
    {
        isPlaying = true;
        fishingBarUI.SetActive(true);
        targetAreaIndicator.gameObject.SetActive(true);
        currentPosition = 0f;
        successTimer = 0f;
        GenerateNewTarget();
    }

    void FinishFishing(bool success)
    {
        isPlaying = false;
        fishingBarUI.SetActive(false);
        targetAreaIndicator.gameObject.SetActive(false);
        
        if (success)
        {
            havefire.SetActive(true);
            talkUI.SetActive(true);
            gameObject.SetActive(false);
            this.enabled = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isInRange = true;
            tip.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isInRange = false;
            if (isPlaying)
            {
                FinishFishing(false);
            }
        }
    }

}
