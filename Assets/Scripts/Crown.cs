using UnityEngine;

public class Crown : MonoBehaviour
{
    public bool pointsCheck = true;
    void Start()
    {
        if (pointsCheck) {
            if (GameState.state.PB < 48) gameObject.SetActive(false);
        }
        else {
            if (GameState.state.PB >= 48)
            {
                if (GameState.state.bestTime > 60f) gameObject.SetActive(false);
            }
            else gameObject.SetActive(false);
        }
    }
}
