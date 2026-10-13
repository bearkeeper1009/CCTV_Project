using UnityEngine;

public class TestMonter1 : AbstractMonster
{
   public override void Exit()
   {
      base.Exit();
      energy = 100;
   }
}
