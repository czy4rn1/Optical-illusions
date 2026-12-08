using TMPro;
using UnityEngine;

public class BestTime : MonoBehaviour
{
    TMP_Text info;
    void Start()
    {
        info = GetComponent<TMP_Text>();
        if (info != null)
        {
            if (GameState.state.bestTime <= 60f) info.text = $"Czas najlepszego przejścia: {(int)GameState.state.bestTime}s";
            else if (GameState.state.bestTime >= 999999f) info.text = "Czas najlepszego przejścia: nie ukończono gry";
            else info.text = $"Czas najlepszego przejścia: {(int)(GameState.state.bestTime/60)}min {(int)(GameState.state.bestTime%60)}s";
        }
    }
}
