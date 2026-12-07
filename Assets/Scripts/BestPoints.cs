using TMPro;
using UnityEngine;

public class BestPoints : MonoBehaviour
{
    TMP_Text info;
    void Start()
    {
        info = GetComponent<TMP_Text>();
        if (info != null)
        {
            info.text = $"Rekord punktów: {GameState.state.PB}/{GameState.state.maxPoints}";
        }
    }
}
