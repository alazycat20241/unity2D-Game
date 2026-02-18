using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine.SceneManagement;

public class dialog : MonoBehaviour
{
    public TMP_Text textlabel;
    public GameObject people;
    public TMP_Text name0;
    public GameObject namelabel;

    public GameObject endpoint;

    //对话信息
    [SerializeField] private List<string> textList = new List<string>();
    //当前是第几段对话
    [SerializeField] private int index = 0;
    //文本组件
    public TextAsset text;
    public float textspeed;

    public bool textfinished;
    //所有人物
    [Header("头像")]
    public Sprite face1;
    public TMP_Text name1;
    public TMP_Text name2;

    void Awake()
    {
        people.SetActive(false);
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
        if (Input.GetMouseButtonDown(0)&&textfinished)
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
        textfinished=false;
        textlabel.text = "";

        switch (textList[index])
        {
            case "老兵\r":
                namelabel.SetActive(true);
                name0.text = name2.text;
                index++; 
                break;
            case "A\r":
                namelabel.SetActive(true);
                people.SetActive(true);
                name0.text= name1.text;
                index++; 
                break;
            case "C\r":
                namelabel.SetActive(false);
                index++;
                break;
        }

        for (int i = 0; i < textList[index].Length; i++)
        {
            textlabel.text += textList[index][i];

            yield return new WaitForSeconds(textspeed);
        }
        textfinished=true;
        index++;
    }
}
