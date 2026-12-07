using UnityEngine;

public class RotateFigure : MonoBehaviour
{
    public Question q;
    public GameObject[] figures;
    int curFig = 0;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow) && q.enableAction) curFig = Mathf.Clamp(curFig+1, 0, figures.Length-1);
        if (Input.GetKeyDown(KeyCode.LeftArrow) && q.enableAction) curFig = Mathf.Clamp(curFig-1, 0, figures.Length-1);
        DrawFigs(curFig);
    }

    void DrawFigs(int fig)
    {
        for(int i=0; i<figures.Length; i++)
        {
            if (i == fig) figures[i].SetActive(true);
            else figures[i].SetActive(false);
        }
    }

    void OnDisable()
    {
        curFig = 0;
    }
}
