using UnityEngine;

public class SwapPhotos : MonoBehaviour
{
    public Sprite ogS;
    public Sprite swapS;
    public Question q;
    SpriteRenderer sr;
    public DYIChess dc;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && q.enableAction)
        {
            if (dc != null && dc.chessActive) return;
            sr.sprite = sr.sprite == ogS ? swapS : ogS;
        }
    }

    void OnDisable()
    {
        sr.sprite = ogS;
    }
}
