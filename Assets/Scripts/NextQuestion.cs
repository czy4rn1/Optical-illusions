using UnityEngine;

public class NextQuestion : MyButton
{
    public int curType;
    public Bootstrap b;

    public override void ButtonFunction()
    {
        b.BackToChoice();
        b.OpenQuestion(curType+1);
    }
}
