using System.Collections;
using NUnit.Framework.Internal.Filters;
using Unity.Mathematics;
using UnityEngine;

namespace WorkFolder.PJH._00.Scripts.Manager
{
    public class PJH_SoundManager : MonoBehaviour
    {
        
        [Header("일반 효과음")]
        [SerializeField] private AudioSource sfxSource;
        
        
        [Header("노이즈 효과음")]
        [SerializeField] private AudioSource cameraNoiseSource;
        [SerializeField] private AudioClip cameraNoiseClip;
        [SerializeField, Range(0f, 1f)]
        private float cameraNoiseVolume = 0.2f;

        private Coroutine cameraNoiseRoutine;
        
        [Header("백색 소음 효과음")]
        [SerializeField] private AudioSource whiteNoiseSource;



        public void PlaySfx(AudioClip clip, float volume = 1f)
        {
            if(clip == null || sfxSource == null) return;
            sfxSource.PlayOneShot(clip, volume);
        }

        public void PlayCameraNoise()
        {
            if (cameraNoiseSource == null || cameraNoiseClip == null) return;
            
            if(cameraNoiseRoutine != null)
                StopCoroutine(cameraNoiseRoutine);    
            
            cameraNoiseRoutine = StartCoroutine(PlayCameraNoiseRoutine());
        }

        private IEnumerator PlayCameraNoiseRoutine()
        {
            if (cameraNoiseSource.isPlaying)
                yield return FadeNoiseToZero(0.01f);

            cameraNoiseSource.Stop();
            cameraNoiseSource.clip = cameraNoiseClip;
            cameraNoiseSource.loop = false;
            cameraNoiseSource.pitch = 1f;
            cameraNoiseSource.volume = cameraNoiseVolume;
            cameraNoiseSource.Play();

            float fadeTime = Mathf.Min(0.04f, cameraNoiseClip.length);
            float holdTime = cameraNoiseClip.length - fadeTime;
            
            yield return new WaitForSeconds(holdTime);
            yield return FadeNoiseToZero(fadeTime);
            
            cameraNoiseSource.Stop();
            cameraNoiseRoutine = null;

        }

        private IEnumerator FadeNoiseToZero(float duration)
        {
            float startVolume = cameraNoiseSource.volume;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                cameraNoiseSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
                yield return null;
            }

            cameraNoiseSource.volume = 0f;
        }

        private void OnDisable()
        {
            if (cameraNoiseRoutine != null)
            {
                StopCoroutine(cameraNoiseRoutine);
                cameraNoiseRoutine = null;
            }
            
            if(cameraNoiseSource !=null)
                cameraNoiseSource.Stop();
        }
    }
}
