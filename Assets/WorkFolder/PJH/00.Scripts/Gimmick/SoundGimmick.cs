using UnityEngine;
using WorkFolder.BK._00_Script;
using WorkFolder.PJH._00.Scripts.Camera;

namespace WorkFolder.PJH._00.Scripts.Gimmick
{
    public class SoundGimmick : MonoBehaviour
    {
        [SerializeField] private CameraMove cameraMove;
        [SerializeField] private AudioClip lureSfx;
        [SerializeField] private int useAmount;
        
        public int UseAmount => useAmount;

        private float cooldownDuration;
        private float cooldownEndsAt;

        public bool IsCoolingDown => Time.unscaledTime < cooldownEndsAt;

        public float CooldownProgress
        {
            get
            {
                if (!IsCoolingDown)
                    return 1f;

                float remaining = cooldownEndsAt - Time.unscaledTime;
                return Mathf.Clamp01(1f - remaining / cooldownDuration);
            }
        }
        

        public void MakeSound(int targetCameraIndex)
        {
            var game = GameManager.Instance;
            if (game == null || !game.IsGamePlaying || IsCoolingDown ||
                cameraMove == null || targetCameraIndex < 0 ||
                lureSfx == null || game.SoundManager == null)
                return;

            var electrical = game.ElectricalManager;
            if (!electrical.CanUseElectrical() || electrical.CurrentEt < useAmount)
                return;

            int sourceCam = cameraMove.CurrentCameraIndex + 1;
            int targetCam = targetCameraIndex + 1;
            if (!MonsterMoveV2.TryLureFromCamera(sourceCam, targetCam))
                return;

            cooldownDuration = lureSfx.length;
            cooldownEndsAt = Time.unscaledTime + cooldownDuration;
            game.SoundManager.PlaySfx(lureSfx);
            electrical.UseElectrical(useAmount);
        }
    }
}