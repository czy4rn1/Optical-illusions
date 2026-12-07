using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TestBootstrap : MonoBehaviour
{
    public TestQuestion[] questions;
    TestQuestion curQ;
    int currentQ = 0;
    bool testStarted = false;
    float curTime = 0f;
    public TMP_Text timer;
    public GameObject StartButton;
    public TMP_Text info;
    public GameObject MenuButton;

    List<TestQuestion> realQuestions = new List<TestQuestion>();

    void Start()
    {
        MenuButton.SetActive(false);
        RandomizeQuestions();
        foreach(var q in questions) q.gameObject.SetActive(false);
        StartButton.SetActive(true);
    }

    void Update()
    {
        if (testStarted) curTime += Time.deltaTime;
        DrawTime();
        
    }

    void DrawTime()
    {
        if (curTime <= 60f) timer.text = $"Czas: {(int)curTime}s";
        else timer.text = $"Czas: {(int)(curTime/60)}min {(int)(curTime%60)}s";
    }

    public void NextQuestion()
    {
        if(currentQ == 0) {
            testStarted = true;
            Destroy(StartButton);
        }
        else curQ.gameObject.SetActive(false);
        if (currentQ < questions.Length) {
            curQ = questions[currentQ++];
            if (curQ != null) {
                curQ.gameObject.SetActive(true); 
                curQ.OpenQuestion();
            }
        }
        else
        {
            EndGame();
        }
    }

    void EndGame()
    {
        testStarted = false;
        info.text = "";
        if (GameState.state.points >= GameState.state.PB) {
            info.text = $"Pobiłeś swój rekord punktów! Twój wynik to {GameState.state.points} pkt!\n";
            GameState.state.PB = GameState.state.points;
            if (curTime < GameState.state.bestTime) GameState.state.bestTime = curTime;
        }
        else info.text = $"Twój wynik to {GameState.state.points} pkt! Twój rekord to {GameState.state.PB}.\n";
        if (curTime <= 60f) info.text += $"Twój czas przejścia to {(int)curTime}s.\n";
        else info.text += $"Twój czas przejścia to {(int)(curTime/60)}min {(int)(curTime%60)}s.\n";
        MenuButton.SetActive(true);
        GameState.state.Save();

        
    }

    public void RandomizeQuestions()
    {
        foreach (var b in questions) realQuestions.Add(b);
        for(int i=realQuestions.Count-1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            TestQuestion tmp = realQuestions[i];
            realQuestions[i] = realQuestions[j];
            realQuestions[j] = tmp;
        }
        for(int i=0; i<realQuestions.Count; i++)
        {
            questions[i] = realQuestions[i];
        }
    }
}
