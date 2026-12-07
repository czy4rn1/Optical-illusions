using TMPro;
using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    public Question[] questions;
    public TMP_Text title;
    public string titleText;
    public GameObject allButtons;
    public GameObject[] backNext;
    public NextQuestion nq;
    Question curQ;
    void Start()
    {
        foreach(var q in questions) q.gameObject.SetActive(false);
        foreach(var b in backNext) b.SetActive(false);
        allButtons.SetActive(true);
        GameState.state.points = 0;
        GameState.state.finishedQuestions.Clear();
    }

    public void OpenQuestion(int type)
    {
        foreach (var q in questions)
        {
            if (q.type == type) {
                title.text = q.title;
                q.info.text = q.question;
                q.RandomizeButtons();
                q.gameObject.SetActive(true);
                curQ = q;
                nq.curType = type;
                foreach (var b in backNext) b.SetActive(true);
                allButtons.SetActive(false);
                return;
            }
        }
    }

    public void BackToChoice()
    {
        if (curQ != null)
        {
            curQ.Reset();
            title.text = titleText;
            allButtons.SetActive(true);
            foreach (var b in backNext) b.SetActive(false);
        }
    }
}
