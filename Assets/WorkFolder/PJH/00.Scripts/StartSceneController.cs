using UnityEngine;

namespace WorkFolder.PJH._00.Scripts
{
    public class StartSceneController : MonoBehaviour
    {
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip clickSound;


        public void PlaySfx()
        {
            audioSource.PlayOneShot(clickSound);
        }


        public void ExitButton()
        {
            Application.Quit();
        }
    }
}
