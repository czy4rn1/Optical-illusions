using TMPro;
using UnityEngine;

public class DYIChess : MonoBehaviour
{
    public Question question;
    public Chessboard cs;
    public SwapPhotos sp;
    public ChooseColor[] buttons = new ChooseColor[4];
    public bool chessActive = false;
    public GameObject def;
    public TMP_Text info;
    string ogInfoText;
    Color ogInfoColor;
    public GameObject[] backNext;


    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X) && question.enableAction && !chessActive)
        {
            chessActive = true;
            def.SetActive(false);
            cs.gameObject.SetActive(true);
            sp.gameObject.SetActive(false);
            foreach (var b in buttons) b.transform.parent.gameObject.SetActive(true);
            ogInfoText = info.text;
            ogInfoColor = info.color;
            info.text = "Wybierz kolor";
            info.color = new Color (1, 1, 1);
            foreach(var b in backNext) b.SetActive(false);
        }
        else if (Input.GetKeyDown(KeyCode.X) && question.enableAction && chessActive)
        {
            chessActive = false;
            info.text = ogInfoText;
            info.color = ogInfoColor;
            def.SetActive(true);
            chessActive = false;
            cs.gameObject.SetActive(false);
            foreach (var b in buttons) b.transform.parent.gameObject.SetActive(false);
            sp.gameObject.SetActive(true);
            foreach(var b in backNext) b.SetActive(true);
            
        }
    }
}
