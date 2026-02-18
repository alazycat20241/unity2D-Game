using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Xml;
using TMPro;
using UnityEngine;

public class dia2 : MonoBehaviour
{
    public TMP_Text textlabel;
    public GameObject endpoint;
    public GameObject background;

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
        textfinished = true;
        GetTextFormFile(text);
    }

    private void OnEable()
    {
        textfinished = true;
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
