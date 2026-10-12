using UnityEngine;

public class ExitBtn : MonoBehaviour
{
   public void Exit()
   {
      Application.Quit();
      Debug.Log("나가짐");
   }
}
