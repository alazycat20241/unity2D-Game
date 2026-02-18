using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class dialog1 : MonoBehaviour
{
    [SerializeField] private GameObject talkUI;
    public TMP_Text textlabel;
    public GameObject people;
    public TMP_Text name0;
    public GameObject namelabel;
    public GameObject background;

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

    //
    public GameObject endpoint;
    void Awake()
    {
        background.SetActive(true);
        endpoint.SetActive(false);
        people.SetActive(false);
        talkUI.SetActive(true);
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
            textfinished = false;
            index = 0; 
            endpoint.SetActive(true);
            talkUI.SetActive(false);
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

        switch (textList[index])
        {
            case "A\r":
                namelabel.SetActive(true);
                people.SetActive(true);
                name0.text = name1.text;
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
        textfinished = true;
        index++;
    }
    
}
