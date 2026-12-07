using UnityEngine.SceneManagement;

public class TestButton : MyButton
{
    public bool notTest;
    public override void ButtonFunction()
    {
        if (!notTest) SceneManager.LoadScene("TestWiedzy");
        else SceneManager.LoadScene("TitleScene");
    }
}
