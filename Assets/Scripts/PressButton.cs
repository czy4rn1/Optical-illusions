using TMPro;
using UnityEngine;

public class PressButton : MonoBehaviour
{
    public TMP_Text text;
    public string answer;

    public void AnswerQuestion()
    {
        text.text = answer;
        text.gameObject.SetActive(true);

    }
}
