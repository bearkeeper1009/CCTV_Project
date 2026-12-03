using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

namespace WorkFolder.PJH._00.Scripts.Monster
{
    public class MonsterDeadPlayer : MonoBehaviour
    {
        [SerializeField] private VideoPlayer videoPlayer;
        [SerializeField] private RawImage videoImage;
        [SerializeField] private CanvasGroup monsterVideoPanel;


        private void Awake()
        {
            videoPlayer.loopPointReached += OnVideoEnd;
        }

        private void OnDestroy()
        {
            videoPlayer.loopPointReached -= OnVideoEnd;
        }


        public void ShowVideo(VideoClip clip)
        {
            if (clip == null) return;
            GameManager.Instance.StopGame();
            videoPlayer.Stop();
            monsterVideoPanel.alpha = 1f;
            monsterVideoPanel.blocksRaycasts = true;
            
            
            videoPlayer.clip = clip;

            if (clip.audioTrackCount > 0)
            {
                videoPlayer.SetTargetAudioSource(0, GetComponent<AudioSource>());
            }
            
            videoPlayer.Play();
        }

        private void OnVideoEnd(VideoPlayer player)
        {
            player.Stop();
            SceneManager.LoadScene(3);
        }

    }
}
