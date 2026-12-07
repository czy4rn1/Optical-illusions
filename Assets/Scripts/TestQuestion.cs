using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TestQuestion : MonoBehaviour
{
    public string question;
    public TMP_Text info;
    public GameObject[] buttons;
    public int qType = 100;
    List<float> buttonsY = new List<float>();

    public TestBootstrap tb;

    public void OpenQuestion()
    {
        RandomizeButtons();
        info.text = question;
        foreach (var b in buttons) b.SetActive(true);
    }

    public void ChooseAnswer(bool correct)
    {
        if (correct) GameState.state.AddPoint(qType, false);
        foreach (var b in buttons) b.SetActive(false);
        tb.NextQuestion();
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
