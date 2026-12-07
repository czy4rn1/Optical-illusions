using TMPro;
using UnityEngine;

public class PointDisplay : MonoBehaviour
{
    TMP_Text text;
    void Start()
    {
        text = GetComponent<TMP_Text>();
    }
    void Update()
    {
        text.text = $"Punkty: {GameState.state.points}/{GameState.state.maxPoints}";
    }
}
