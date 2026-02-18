using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class dialog0 : MonoBehaviour
{
    public TMP_Text textlabel;
    public GameObject background;
    public GameObject endpoint;

    //对话信息
    [SerializeField] private List<string> textList = new List<string>();
    //当前是第几段对话
    [SerializeField] private int index = 0;
    //文本组件
    public TextAsset text;
    public float textspeed;

    public bool textfinished;

    void Awake()
    {
        background.SetActive(true);
        endpoint.SetActive(false);
        textfinished = true;
        GetTextFormFile(text);
    }

    private void OnEable()
    {
        StartCoroutine(SetTextUI());
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && index == textList.Count)
        {
            endpoint.SetActive(true);
            gameObject.SetActive(false);
            index = 0;
            return;
            
        }
        if (Input.GetMouseButtonDown(0) && textfinished)
        {
            StartCoroutine(SetTextUI());
        }
    }

    private void GetTextFormFile(TextAsset file)
    {
        textList.Clear();
        index = 0;

        var LineDate = file.text.Split('\n');

        foreach (var line in LineDate)
        {
            textList.Add(line);
        }
    }

    IEnumerator SetTextUI()
    {
        textfinished = false;
        textlabel.text = "";

        for (int i = 0; i < textList[index].Length; i++)
        {
            textlabel.text += textList[index][i];

            yield return new WaitForSeconds(textspeed);
        }
        textfinished = true;
        index++;
    }
}
