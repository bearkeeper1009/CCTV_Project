using UnityEngine;

public abstract class AbstractMonster:MonoBehaviour
{
   protected int energy;

   public virtual void Exit()
   {
      Debug.Log("Exit");
   }
}
