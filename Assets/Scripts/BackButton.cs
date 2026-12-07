using UnityEngine;

public class BackButton : MyButton
{
    public Bootstrap b;
    public override void ButtonFunction()
    {
        b.BackToChoice();
    }
}
