using TMPro;
using UnityEngine;

public class AllPhotos : MonoBehaviour
{
    bool opened = false;

    public GameObject title;
    public GameObject[] buttons;
    public TMP_Text info;
    
    void Start()
    {
        info.gameObject.SetActive(false);
    }

    void Update()
    {
        if (opened && Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    public void Open()
    {
        title.SetActive(false);
        foreach (var b in buttons) b.SetActive(false);
        info.gameObject.SetActive(true);
         opened = true;
    }

    void Close()
    {
        title.SetActive(true);
        foreach (var b in buttons) b.SetActive(true);
        info.gameObject.SetActive(false);
        opened = false;
    }
}
