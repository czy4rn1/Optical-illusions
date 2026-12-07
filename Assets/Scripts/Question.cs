using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Question : MonoBehaviour
{
    public string title;
    public int type;
    public string question;
    public TMP_Text info;
    public TMP_Text def;
    public GameObject[] buttons;
    public bool enableAction = false;
    List<float> buttonsY = new List<float>();
    bool hadBadAnswer = false;

    public void ChooseAnswer(bool correct)
    {
        if (!correct) hadBadAnswer = true;
        info.text = correct ? "Zgadza się!" : "Źle!";
        info.color = new Color(correct ? 0 : 255, correct ? 255 : 0, 0);
        foreach (var but in buttons) but.SetActive(false);
        def.gameObject.SetActive(true);
        if (correct) GameState.state.AddPoint(type, hadBadAnswer);
        enableAction = true;
    }

    public void Start()
    {
        foreach (var but in buttons) but.SetActive(true);
        def.gameObject.SetActive(false);
    }

    public void Reset()
    {
        info.text = "";
        info.color = new Color(255, 255, 255);
        foreach (var but in buttons) but.SetActive(true);
        def.gameObject.SetActive(false);
        enableAction = false;
        buttonsY.Clear();
        gameObject.SetActive(false);
    }

    public void RandomizeButtons()
    {
        foreach (var b in buttons) buttonsY.Add(b.transform.position.y);
        for(int i=buttonsY.Count-1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            float tmp = buttonsY[i];
            buttonsY[i] = buttonsY[j];
            buttonsY[j] = tmp;
        }
        for (int i=0; i<buttonsY.Count; i++)
        {
            buttons[i].transform.position = new Vector3(buttons[i].transform.position.x, buttonsY[i], buttons[i].transform.position.z);
        }
    }


}
