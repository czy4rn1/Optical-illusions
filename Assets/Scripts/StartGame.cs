using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MyButton
{
    override public void ButtonFunction()
    {
        SceneManager.LoadScene("Game");
    }
}
